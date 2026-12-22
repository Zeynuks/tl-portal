using Application.UseCases.CandidateInvitations;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateInvitationRepository( TlPortalDbContext db ) : ICandidateInvitationRepository
    {
        public Task<CandidateInvitation?> GetByIdAsync( Guid id )
        {
            return db.CandidateInvitations.SingleOrDefaultAsync( item => item.Id == id );
        }

        public Task<CandidateInvitation?> GetByTokenHashAsync( string tokenHash )
        {
            return db.CandidateInvitations.SingleOrDefaultAsync( item => item.TokenHash == tokenHash );
        }

        public async Task<IReadOnlyList<CandidateInvitation>> GetUnacceptedInvitationsAsync( Guid accountId )
        {
            return await db.CandidateInvitations.Where( item => item.AccountId == accountId && item.AcceptedAt == null
            ).ToListAsync();
        }

        public void Add( CandidateInvitation invitation )
        {
            db.CandidateInvitations.Add( invitation );
        }

        public Task<CandidateInvitation?> GetLatestByAccountIdAsync( Guid accountId )
        {
            return db.CandidateInvitations
                .Where( item => item.AccountId == accountId )
                .OrderByDescending( item => item.CreatedAt )
                .ThenByDescending( item => item.Id )
                .FirstOrDefaultAsync();
        }
    }
}