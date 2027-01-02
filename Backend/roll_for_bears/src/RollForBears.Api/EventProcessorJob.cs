using MediatR;

namespace RollForBears.Api;

internal sealed class EventProcessorJob(InMemoryMessageQueue queue, IServiceScopeFactory serviceScopeFactory, 
    ILogger<EventProcessorJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var e in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = serviceScopeFactory.CreateScope();
                var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
                await publisher.Publish(e, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Something went wrong! {EventId}", e.Uuid);
            }
        }
    }
}