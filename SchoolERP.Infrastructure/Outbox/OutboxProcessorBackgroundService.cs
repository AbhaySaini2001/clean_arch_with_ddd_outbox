using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting; 
using Microsoft.Extensions.Logging;
using SchoolERP.Infrastructure.Persistence.Data;

namespace SchoolERP.Infrastructure.Outbox
{
    public class OutboxProcessorBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxProcessorBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Outbox Processor Started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();

                    var context = scope.ServiceProvider.GetRequiredService<SchoolDbContext>();
                    var publisher = scope.ServiceProvider.GetRequiredService<IOutboxMessagePublisher>();

                    var messages = await context.OutboxMessages
                        .Where(x => x.ProcessedOn == null)
                        .OrderBy(x => x.OccurredOn)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                    foreach (var message in messages)
                    {
                        try
                        {
                            await publisher.PublishAsync(message, stoppingToken);

                            message.ProcessedOn = DateTime.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            message.Error = ex.ToString();
                            logger.LogError(ex, "Failed to process outbox event");
                        }
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Outbox Processor Error");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
