using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates
{
    internal sealed class CandidateAccountOperations(
        ICandidateRepository candidateRepository,
        ICandidateReadRepository candidateReadRepository,
        IUserRepository userRepository,
        IRefreshSessionRepository sessionRepository
    )
    {
        public async Task<OperationResult<User>> FindAsync( Guid id, Guid actorId )
        {
            Candidate? candidate = await candidateRepository.GetByIdAsync( id );
            User? account = candidate is null ? null : await userRepository.GetByIdAsync( candidate.AccountId );
            if ( account is null )
            {
                return OperationResult<User>.Failure( OperationError.NotFound );
            }

            CandidateDependencies? dependencies = await candidateReadRepository.GetDependenciesAsync( id );
            if ( account.Id == actorId || dependencies is not { HasOtherProfile: false } )
            {
                return OperationResult<User>.Failure( OperationError.Conflict );
            }

            return OperationResult<User>.Success( account );
        }

        public async Task RevokeSessionsAsync( Guid accountId, DateTime now )
        {
            IReadOnlyList<RefreshSession> sessions = await sessionRepository.ListUnrevokedSessionsAsync( accountId );
            foreach ( RefreshSession session in sessions )
            {
                session.Revoke( now );
            }
        }
    }
}