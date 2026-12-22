using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.CandidateInvitations.Queries.GetLatestInvitation
{
    internal sealed class GetLatestInvitationQueryHandler(
        ICandidateRepository candidateRepository,
        ICandidateInvitationRepository invitationRepository,
        IUserRepository userRepository,
        TimeProvider clock
    )
        : IQueryHandlerWithResult<GetLatestInvitationQuery, InvitationStateResult>
    {
        public async Task<OperationResult<InvitationStateResult>> HandleAsync( GetLatestInvitationQuery query )
        {
            Candidate? candidate = await candidateRepository.GetByIdAsync( query.CandidateId );
            CandidateInvitation? invitation = candidate is null
                ? null
                : await invitationRepository.GetLatestByAccountIdAsync( candidate.AccountId );

            if ( invitation is null ||
                 ( invitation.IssuedByAccountId != query.ActorId &&
                   !await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin ) ) )
            {
                return OperationResult<InvitationStateResult>.Failure( OperationError.NotFound );
            }

            DateTime now = clock.GetUtcNow().UtcDateTime;
            User? account = await userRepository.GetByIdAsync( invitation.AccountId );
            DateTime? resendAvailableAt = null;
            if ( account is null )
            {
                return OperationResult<InvitationStateResult>.Failure( OperationError.NotFound );
            }

            if ( account.Status == UserStatus.Invited )
            {
                IReadOnlyList<CandidateInvitation> open =
                    await invitationRepository.GetUnacceptedInvitationsAsync( invitation.AccountId );
                DateTime availableAt = open.Append( invitation ).Max( item => item.ResendAvailableAt );
                resendAvailableAt = availableAt > now ? availableAt : null;
            }

            InvitationStateResult result = new(
                invitation.Id,
                invitation.GetStatus( now ).ToString(),
                invitation.ExpiresAt,
                resendAvailableAt
            );

            return OperationResult<InvitationStateResult>.Success( result );
        }
    }
}