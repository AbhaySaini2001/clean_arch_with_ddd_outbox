using SchoolERP.Application.Abstractions.Services;

namespace SchoolERP.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        public Task SendAsync(string to, string subject, string body)
        {
            // TODO: connect to SMTP / SendGrid / MailKit / SES
            Console.WriteLine($"Sending mail to {to}: {subject}");
            return Task.CompletedTask;
        }
    }
}
