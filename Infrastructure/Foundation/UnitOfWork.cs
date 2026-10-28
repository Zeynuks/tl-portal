using System.Data;
using Application;
using Application.CQRSInterfaces;
using Domain.Common;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Infrastructure.Foundation
{
    public class UnitOfWork( TlPortalDbContext dbContext ) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            DateTime now = DateTime.UtcNow;
            dbContext.ChangeTracker.DetectChanges();

            ApplySoftDelete( now );
            ApplyAudit( now );

            await dbContext.SaveChangesAsync();
        }

        public async Task<T> InTransactionAsync<T>( Func<Task<T>> action )
        {
            for ( int attempt = 1;; attempt++ )
            {
                await using IDbContextTransaction transaction = await dbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable
                );
                try
                {
                    T result = await action();
                    await transaction.CommitAsync();

                    return result;
                }
                catch ( Exception error ) when ( IsRetryable( error ) && attempt < 4 )
                {
                    dbContext.ChangeTracker.Clear();
                }
                catch ( Exception error ) when ( IsRetryable( error ) ||
                                                 SqlState( error ) == PostgresErrorCodes.UniqueViolation )
                {
                    throw new WriteConflictException();
                }
            }
        }

        private static bool IsRetryable( Exception error )
        {
            return error is DbUpdateConcurrencyException ||
                   SqlState( error ) is PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.DeadlockDetected;
        }

        private static string? SqlState( Exception error )
        {
            for ( Exception? current = error; current is not null; current = current.InnerException )
            {
                if ( current is PostgresException postgresError )
                {
                    return postgresError.SqlState;
                }
            }

            return null;
        }

        private void ApplySoftDelete( DateTime now )
        {
            List<EntityEntry<ISoftDeletable>> entries =
            [
                .. dbContext.ChangeTracker
                    .Entries<ISoftDeletable>()
                    .Where( entry => entry.State == EntityState.Deleted )
            ];

            foreach ( EntityEntry<ISoftDeletable> entry in entries )
            {
                entry.State = EntityState.Unchanged;
                entry.Property( x => x.DeletedAt ).CurrentValue = now;
                entry.Property( x => x.DeletedAt ).IsModified = true;
            }
        }

        private void ApplyAudit( DateTime now )
        {
            List<EntityEntry<ITrackable>> entries =
            [
                .. dbContext.ChangeTracker
                    .Entries<ITrackable>()
                    .Where( entry =>
                        entry.State is EntityState.Added or EntityState.Modified )
            ];

            foreach ( EntityEntry<ITrackable> entry in entries )
            {
                switch ( entry.State )
                {
                    case EntityState.Added:
                        entry.Property( x => x.CreatedAt ).CurrentValue = now;
                        break;

                    case EntityState.Modified:
                        entry.Property( x => x.UpdatedAt ).CurrentValue = now;
                        entry.Property( x => x.UpdatedAt ).IsModified = true;
                        break;
                    case EntityState.Detached:
                    case EntityState.Unchanged:
                    case EntityState.Deleted:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }
}