using Microsoft.EntityFrameworkCore;
using SchoolERP.Domain.Common;
using SchoolERP.Domain.Students.Entities;
using SchoolERP.Infrastructure.Persistence.Models;

namespace SchoolERP.Infrastructure.Persistence.Data
{
    public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) 
        : DbContext(options)
    {
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
        public DbSet<Student> Students => Set<Student>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all IEntityTypeConfiguration classes
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);

            // Ignore Domain Events
            modelBuilder.Ignore<DomainEvent>();

            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // Apply soft-delete filter only for BaseEntity-derived entities
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(SchoolDbContext)
                        .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                        ?.MakeGenericMethod(entityType.ClrType);

                    method?.Invoke(null, [modelBuilder]);
                }
            }

        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // -------------------------------------------------------
            // 1. Soft-delete handling
            // -------------------------------------------------------
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Deleted)
                {
                    entry.Entity.MarkDeleted(null); // Replace null with userId later
                    entry.State = EntityState.Modified;
                }
            }

            // -------------------------------------------------------
            // 2. Extract all domain events from tracked entities
            // -------------------------------------------------------
            var domainEvents = ChangeTracker
                .Entries<BaseEntity>()
                .SelectMany(e => e.Entity.DomainEvents)
                .ToList();

            // -------------------------------------------------------
            // 3. Convert domain events into Outbox messages
            // -------------------------------------------------------
            foreach (var domainEvent in domainEvents)
            {
                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = domainEvent.GetType().AssemblyQualifiedName!,
                    Payload = System.Text.Json.JsonSerializer.Serialize(
                        domainEvent,
                        domainEvent.GetType()
                    ),
                    OccurredOn = domainEvent.OccurredOn
                };

                OutboxMessages.Add(outboxMessage);
            }

            // -------------------------------------------------------
            // 4. Clear domain events so they are not re-processed
            // -------------------------------------------------------
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                entry.Entity.ClearDomainEvents();
            }

            // -------------------------------------------------------
            // 5. Save ALL changes in a single database transaction
            // -------------------------------------------------------
            return await base.SaveChangesAsync(cancellationToken);
        }


        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder) where TEntity : BaseEntity
        {
            builder.Entity<TEntity>().HasQueryFilter(e => e.DeletedAt == null);
        }
    }
}
