using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Events
{
    public class StudentCreatedEvent(Guid studentId, string email) : DomainEvent
    {
        public Guid StudentId { get; } = studentId;
        public string Email { get; } = email;
    }
}
