using MediatR;
using SchoolERP.Application.Events;
using SchoolERP.Domain.Common;
using SchoolERP.Infrastructure.Persistence.Models;
using System.Text.Json;

namespace SchoolERP.Infrastructure.Outbox
{
    public class OutboxMessagePublisher(IMediator mediator) : IOutboxMessagePublisher
    {
        private readonly IMediator _mediator = mediator;

        public async Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken = default)
        {
            // -----------------------------------------
            // 1. Resolve domain event type
            // -----------------------------------------
            var domainEventType = Type.GetType(message.Type) 
                ?? throw new InvalidOperationException($"Invalid DomainEvent type: {message.Type}");

            // -----------------------------------------
            // 2. Deserialize domain event
            // -----------------------------------------
            var domainEvent = (DomainEvent?)JsonSerializer.Deserialize(
                message.Payload,
                domainEventType
            );

            if (domainEvent == null)
                throw new InvalidOperationException("DomainEvent deserialization returned null.");

            // -----------------------------------------
            // 3. Try to find a custom Notification<TEvent>
            // -----------------------------------------
            var specificNotificationType = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    t.BaseType?.IsGenericType == true &&
                    t.BaseType.GetGenericTypeDefinition() == typeof(DomainEventNotification<>) &&
                    t.BaseType.GetGenericArguments()[0] == domainEventType)
                .FirstOrDefault();

            object notification;

            if (specificNotificationType != null)
            {
                // Example: StudentCreatedEventNotification
                notification = Activator.CreateInstance(specificNotificationType, domainEvent)!;
            }
            else
            {
                // Fallback: DomainEventNotification<T>
                var genericType = typeof(DomainEventNotification<>).MakeGenericType(domainEventType);
                notification = Activator.CreateInstance(genericType, domainEvent)!;
            }

            // -----------------------------------------
            // 4. Publish through MediatR
            // -----------------------------------------
            await _mediator.Publish((INotification)notification, cancellationToken);
        }
    }
}
