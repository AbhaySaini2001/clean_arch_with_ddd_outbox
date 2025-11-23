namespace SchoolERP.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();

        // --- Audit Fields ---
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }
        public DateTime? DeletedAt { get; protected set; }

        public string? CreatedBy { get; protected set; }
        public string? UpdatedBy { get; protected set; }
        public string? DeletedBy { get; protected set; }


        // --- Domain Events ---
        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        // --- Audit Helpers ---
        public void MarkCreated(string? userId)
        {
            CreatedBy = userId;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkUpdated(string? userId)
        {
            UpdatedBy = userId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkDeleted(string? userId)
        {
            DeletedBy = userId;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
