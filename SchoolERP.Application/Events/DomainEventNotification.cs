using SchoolERP.Domain.Common;

namespace SchoolERP.Application.Events
{
    public class DomainEventNotification<TDomainEvent> : IDomainEventNotification<TDomainEvent>
        where TDomainEvent : DomainEvent
    {
        public TDomainEvent DomainEvent { get; }

        public DomainEventNotification(TDomainEvent domainEvent)
        {
            DomainEvent = domainEvent;
        }
    }
}
