using SchoolERP.Infrastructure.Persistence.Models;

namespace SchoolERP.Infrastructure.Outbox
{
    public interface IOutboxMessagePublisher
    {
        Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken = default);
    }
}
