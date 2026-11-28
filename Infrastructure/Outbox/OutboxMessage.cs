using System.Text.Json;
using Application.Interfaces;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Outbox
{
    internal sealed class OutboxMessage
    {
        public string Id { get; init; } = null!;
        public Guid MessageId { get; init; }
        public string Kind { get; init; } = null!;
        public string Payload { get; init; } = null!;
        public DateTime AvailableAt { get; set; }
        public Guid? LeaseId { get; set; }
        public int Failures { get; init; }
        public DateTime? FailedAt { get; init; }
        public DateTime? PublishedAt { get; init; }
        public string? LastError { get; init; }
    }

    internal sealed class EfOutbox( TlPortalDbContext db, TimeProvider clock ) : IOutbox
    {
        public void Enqueue<T>( string key, T message ) where T : notnull
        {
            if ( db.Database.CurrentTransaction is null )
            {
                throw new InvalidOperationException( "Outbox writes require an active database transaction." );
            }

            db.OutboxMessages.Add( new OutboxMessage
            {
                Id = key,
                MessageId = Guid.NewGuid(),
                Kind = typeof( T ).Name,
                Payload = JsonSerializer.Serialize( message ),
                AvailableAt = clock.GetUtcNow().UtcDateTime
            } );
        }
    }
}