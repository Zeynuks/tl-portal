using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Worker
{
    internal sealed class OutboxService( IServiceScopeFactory scopes, ILogger<OutboxService> logger )
        : BackgroundService
    {
        protected override async Task ExecuteAsync( CancellationToken stoppingToken )
        {
            DateTime nextCleanup = DateTime.MinValue;
            while ( !stoppingToken.IsCancellationRequested )
            {
                try
                {
                    await using AsyncServiceScope scope = scopes.CreateAsyncScope();
                    OutboxPublisher publisher = scope.ServiceProvider.GetRequiredService<OutboxPublisher>();
                    if ( DateTime.UtcNow >= nextCleanup )
                    {
                        await publisher.CleanupAsync( stoppingToken );
                        nextCleanup = DateTime.UtcNow.AddHours( 1 );
                    }

                    if ( await publisher.PublishBatchAsync( stoppingToken ) )
                    {
                        continue;
                    }
                }
                catch ( Exception exception ) when ( !stoppingToken.IsCancellationRequested )
                {
                    logger.LogError( exception, "Outbox processing failed." );
                }

                await Task.Delay( TimeSpan.FromSeconds( 2 ), stoppingToken );
            }
        }
    }
}