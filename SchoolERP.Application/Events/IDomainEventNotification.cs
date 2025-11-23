using MediatR;
using SchoolERP.Domain.Common;

namespace SchoolERP.Application.Events
{
    public interface IDomainEventNotification<out TDomainEvent> : INotification
        where TDomainEvent : DomainEvent
    {
        TDomainEvent DomainEvent { get; }
    }
}
