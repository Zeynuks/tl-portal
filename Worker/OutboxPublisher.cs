using System.Text.Json;
using Contracts.Outbox;
using Infrastructure.Foundation.Database;
using Infrastructure.Outbox;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Worker
{
    internal sealed class OutboxPublisher(
        TlPortalDbContext db,
        ISendEndpointProvider endpoints,
        ILogger<OutboxPublisher> logger )
    {
        public async Task<bool> PublishBatchAsync( CancellationToken cancellationToken )
        {
            Guid lease = Guid.NewGuid();
            List<OutboxMessage> messages;
            await using ( IDbContextTransaction transaction =
                         await db.Database.BeginTransactionAsync( cancellationToken ) )
            {
                messages = await db.OutboxMessages.FromSqlRaw( """
                                                               SELECT * FROM "OutboxMessages"
                                                               WHERE "PublishedAt" IS NULL AND "FailedAt" IS NULL AND "AvailableAt" <= now()
                                                               ORDER BY "AvailableAt", "Id" LIMIT 10 FOR UPDATE SKIP LOCKED
                                                               """ ).ToListAsync( cancellationToken );
                foreach ( OutboxMessage message in messages )
                {
                    message.LeaseId = lease;
                    message.AvailableAt = DateTime.UtcNow.AddMinutes( 5 );
                }

                await db.SaveChangesAsync( cancellationToken );
                await transaction.CommitAsync( cancellationToken );
            }

            foreach ( OutboxMessage message in messages )
            {
                await PublishAsync( message, lease, cancellationToken );
            }

            return messages.Count > 0;
        }

        private async Task PublishAsync( OutboxMessage message, Guid lease, CancellationToken cancellationToken )
        {
            IQueryable<OutboxMessage> owned = db.OutboxMessages
                .Where( item => item.Id == message.Id && item.LeaseId == lease );
            using CancellationTokenSource
                timeout = CancellationTokenSource.CreateLinkedTokenSource( cancellationToken );
            timeout.CancelAfter( TimeSpan.FromSeconds( 15 ) );
            try
            {
                await ( message.Kind switch
                {
                    nameof( SendCandidateAdvancementEmailV1 ) =>
                        SendAsync<SendCandidateAdvancementEmailV1>( QueueNames.Advancement, message, timeout.Token ),
                    nameof( DeleteStoredObjectV1 ) =>
                        SendAsync<DeleteStoredObjectV1>( QueueNames.Deletion, message, timeout.Token ),
                    _ => throw new InvalidOperationException( $"Unknown Outbox contract {message.Kind}." )
                } );
            }
            catch ( Exception exception ) when ( !cancellationToken.IsCancellationRequested )
            {
                int failures = message.Failures + 1;
                DateTime now = DateTime.UtcNow;
                DateTime? failedAt = failures >= 5 ? now : null;
                string error = exception.GetType().Name;
                await owned.ExecuteUpdateAsync( update => update
                    .SetProperty( item => item.Failures, failures )
                    .SetProperty( item => item.FailedAt, failedAt )
                    .SetProperty( item => item.LastError, error )
                    .SetProperty( item => item.AvailableAt,
                        now.AddSeconds( 15 * ( 1 << Math.Min( failures - 1, 3 ) ) ) )
                    .SetProperty( item => item.LeaseId, ( Guid? )null ), cancellationToken );
                logger.Log( failedAt.HasValue ? LogLevel.Error : LogLevel.Warning,
                    "Outbox publication {MessageId} ({Kind}) failed on attempt {Attempt} ({Error}).",
                    message.MessageId, message.Kind, failures, error );
                return;
            }

            await owned.ExecuteUpdateAsync( update => update
                .SetProperty( item => item.PublishedAt, DateTime.UtcNow )
                .SetProperty( item => item.LeaseId, ( Guid? )null ), cancellationToken );
            logger.LogInformation( "Published Outbox message {MessageId} ({Kind}).", message.MessageId, message.Kind );
        }

        private async Task SendAsync<T>( string queue, OutboxMessage message, CancellationToken cancellationToken )
            where T : class
        {
            T payload = JsonSerializer.Deserialize<T>( message.Payload )
                        ?? throw new JsonException( "Outbox payload was null." );
            ISendEndpoint endpoint = await endpoints.GetSendEndpoint( new Uri( $"queue:{queue}" ) )
                .WaitAsync( cancellationToken );
            await endpoint.Send( payload, context => context.MessageId = message.MessageId, cancellationToken );
        }

        public async Task CleanupAsync( CancellationToken cancellationToken )
        {
            DateTime cutoff = DateTime.UtcNow.AddDays( -30 );
            await db.Database.ExecuteSqlInterpolatedAsync( $"""
                                                            DELETE FROM "OutboxMessages" WHERE "Id" IN
                                                                (SELECT "Id" FROM "OutboxMessages" WHERE "PublishedAt" < {cutoff} LIMIT 500);
                                                            DELETE FROM "InboxReceipts" WHERE ("Consumer", "MessageId") IN
                                                                (SELECT "Consumer", "MessageId" FROM "InboxReceipts" WHERE "CompletedAt" < {cutoff} LIMIT 500);
                                                            """, cancellationToken );
        }
    }
}