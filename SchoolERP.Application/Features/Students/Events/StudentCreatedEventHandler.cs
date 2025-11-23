using MediatR;
using SchoolERP.Application.Abstractions.Services;

namespace SchoolERP.Application.Features.Students.Events
{
    public class StudentCreatedEventHandler(IEmailService emailService)
                : INotificationHandler<StudentCreatedEventNotification>
    {
        private readonly IEmailService _emailService = emailService;

        public async Task Handle(
            StudentCreatedEventNotification notification,
            CancellationToken cancellationToken)
        {
            var studentId = notification.DomainEvent.StudentId;

            // TODO: Load student or its email if needed
            // Typically we'd use read repo or store email inside event
            // For now, demo email:
            var to = "admin@school.com";
            var subject = "New Student Registered";
            var body = $"A new student has been created with ID: {studentId}";

            await _emailService.SendAsync(to, subject, body);
        }
    }
}
