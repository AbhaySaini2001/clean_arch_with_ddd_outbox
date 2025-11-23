using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Students.Entities;

namespace SchoolERP.Infrastructure.Persistence.Data.EntityConfigurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Table name
            //builder.ToTable("Students");

            // Primary key
            builder.HasKey(x => x.Id);

            // ---------- Audit Fields ----------
            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.CreatedBy)
                .HasMaxLength(100);

            builder.Property(x => x.UpdatedBy)
                .HasMaxLength(100);

            builder.Property(x => x.DeletedBy)
                .HasMaxLength(100);

            // ===== Owned Types =====

            // PersonalInfo
            builder.OwnsOne(x => x.PersonalInfo, info =>
            {
                info.Property(p => p.FirstName).HasMaxLength(100);
                info.Property(p => p.LastName).HasMaxLength(100);
                info.Property(p => p.Gender).HasConversion<int>();
                info.Property(p => p.DateOfBirth);
            });

            // ContactInfo
            builder.OwnsOne(x => x.ContactInfo, contact =>
            {
                contact.Property(c => c.Email).HasMaxLength(150);
                contact.Property(c => c.Phone).HasMaxLength(20);
            });

            // GuardianInfo
            builder.OwnsOne(x => x.GuardianInfo, g =>
            {
                g.Property(p => p.FatherName).HasMaxLength(150);
                g.Property(p => p.MotherName).HasMaxLength(150);
                g.Property(p => p.GuardianPhone).HasMaxLength(20);
            });

            // AcademicInfo
            builder.OwnsOne(x => x.AcademicInfo, a =>
            {
                a.Property(p => p.RollNumber).HasMaxLength(50);
                a.Property(p => p.GradeLevel).HasConversion<int>();
            });

            // Address
            builder.OwnsOne(x => x.Address, addr =>
            {
                addr.Property(p => p.Street).HasMaxLength(200);
                addr.Property(p => p.City).HasMaxLength(100);
                addr.Property(p => p.State).HasMaxLength(100);
                addr.Property(p => p.ZipCode).HasMaxLength(20);
            });

            // Ignore Domain Events at Entity level
            builder.Ignore(x => x.DomainEvents);
        }
    }
}
