using System.Data;
using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Identity;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Infrastructure.Services
{
    internal sealed class IdentityStore( TlPortalDbContext db ) : IIdentityStore
    {
        public Task<User?> FindAccountAsync( Guid id )
        {
            return db.Accounts.SingleOrDefaultAsync( user => user.Id == id );
        }

        public Task<User?> FindAccountAsync( EmailAddress email )
        {
            return db.Accounts.SingleOrDefaultAsync( user => user.Email == email );
        }

        public Task<bool> EmailExistsAsync( EmailAddress email )
        {
            return db.Accounts.IgnoreQueryFilters().AnyAsync( user => user.Email == email );
        }

        public Task<Guid> GetRoleIdAsync( RoleName role )
        {
            return db.Roles.Where( item => item.Code == role ).Select( item => item.Id ).SingleAsync();
        }

        public Task<CandidateInvitation?> FindInvitationAsync( Guid id )
        {
            return db.CandidateInvitations.SingleOrDefaultAsync( item => item.Id == id );
        }

        public Task<CandidateInvitation?> FindInvitationAsync( string tokenHash )
        {
            return db.CandidateInvitations.SingleOrDefaultAsync( item => item.TokenHash == tokenHash );
        }

        public Task<RefreshSession?> FindSessionAsync( string tokenHash )
        {
            return db.RefreshSessions.SingleOrDefaultAsync( item => item.TokenHash == tokenHash );
        }

        public Task<bool> HasRoleAsync( Guid accountId, RoleName role )
        {
            return (
                from assignment in db.AccountRoles
                join item in db.Roles on assignment.RoleId equals item.Id
                where assignment.AccountId == accountId && item.Code == role
                select item.Id
            ).AnyAsync();
        }

        public Task<bool> HasPermissionAsync( Guid accountId, string permission )
        {
            return (
                from assignment in db.AccountRoles
                join grant in db.RolePermissions on assignment.RoleId equals grant.RoleId
                join item in db.Permissions on grant.PermissionId equals item.Id
                where assignment.AccountId == accountId && item.Code == permission
                select item.Id
            ).AnyAsync();
        }

        public async Task<IReadOnlyList<CandidateInvitation>> GetUnacceptedInvitationsAsync( Guid accountId )
        {
            return await db.CandidateInvitations.Where(
                item => item.AccountId == accountId && item.AcceptedAt == null
            ).ToListAsync();
        }

        public void Add( User account )
        {
            db.Accounts.Add( account );
        }

        public void Add( Candidate candidate )
        {
            db.Candidates.Add( candidate );
        }

        public void Add( CandidateInvitation invitation )
        {
            db.CandidateInvitations.Add( invitation );
        }

        public void Add( RefreshSession session )
        {
            db.RefreshSessions.Add( session );
        }

        public async Task<T> InTransactionAsync<T>( Func<Task<T>> action )
        {
            for ( int attempt = 1; ; attempt++ )
            {
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync( IsolationLevel.Serializable );
                try
                {
                    T result = await action();
                    await transaction.CommitAsync();

                    return result;
                }
                catch ( Exception error ) when ( IsRetryable( error ) && attempt < 4 )
                {
                    db.ChangeTracker.Clear();
                }
                catch ( Exception error ) when ( IsRetryable( error ) || SqlState( error ) == PostgresErrorCodes.UniqueViolation )
                {
                    throw new IdentityWriteConflictException();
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
    }
}