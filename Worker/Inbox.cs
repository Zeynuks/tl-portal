using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Worker
{
    internal sealed class Inbox( TlPortalDbContext db, ILogger<Inbox> logger )
    {
        public async Task ExecuteAsync( string consumer, Guid messageId, Func<CancellationToken, Task> action,
            CancellationToken cancellationToken )
        {
            Guid lease = Guid.NewGuid();
            int acquired = await db.Database.ExecuteSqlInterpolatedAsync( $"""
                                                                           INSERT INTO "InboxReceipts" ("Consumer", "MessageId", "LeaseId", "LeaseUntil")
                                                                           VALUES ({consumer}, {messageId}, {lease}, now() + interval '45 seconds')
                                                                           ON CONFLICT ("Consumer", "MessageId") DO UPDATE
                                                                           SET "LeaseId" = EXCLUDED."LeaseId", "LeaseUntil" = EXCLUDED."LeaseUntil"
                                                                           WHERE "InboxReceipts"."CompletedAt" IS NULL AND "InboxReceipts"."LeaseUntil" <= now();
                                                                           """, cancellationToken );
            var receipt = db.InboxReceipts.Where( row => row.Consumer == consumer && row.MessageId == messageId );
            if ( acquired == 0 )
            {
                if ( await receipt.AnyAsync( row => row.CompletedAt != null, cancellationToken ) )
                {
                    return;
                }

                throw new InvalidOperationException( "Inbox receipt is reserved by another delivery." );
            }

            var owned = receipt.Where( row => row.LeaseId == lease );
            using CancellationTokenSource
                timeout = CancellationTokenSource.CreateLinkedTokenSource( cancellationToken );
            timeout.CancelAfter( TimeSpan.FromSeconds( 30 ) );
            try
            {
                await action( timeout.Token );
            }
            catch ( Exception exception ) when ( !cancellationToken.IsCancellationRequested )
            {
                await owned.ExecuteUpdateAsync( update => update
                    .SetProperty( row => row.LeaseUntil, DateTime.UtcNow ), cancellationToken );
                logger.LogWarning( "Consumer {Consumer} failed for {MessageId} ({Error}).",
                    consumer, messageId, exception.GetType().Name );
                throw;
            }

            int completed = await owned.ExecuteUpdateAsync( update => update
                .SetProperty( row => row.CompletedAt, DateTime.UtcNow ), cancellationToken );
            if ( completed == 0 )
            {
                throw new InvalidOperationException( "Inbox reservation expired during delivery." );
            }

            logger.LogInformation( "Consumer {Consumer} completed {MessageId}.", consumer, messageId );
        }
    }
}