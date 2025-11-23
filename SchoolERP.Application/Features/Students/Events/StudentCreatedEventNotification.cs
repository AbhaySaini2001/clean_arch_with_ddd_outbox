using SchoolERP.Application.Events;
using SchoolERP.Domain.Events;

namespace SchoolERP.Application.Features.Students.Events
{
    public class StudentCreatedEventNotification
       : DomainEventNotification<StudentCreatedEvent>
    {
        public StudentCreatedEventNotification(StudentCreatedEvent domainEvent)
            : base(domainEvent)
        {
        }
    }
}
