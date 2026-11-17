using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite
{
    internal sealed class RevokeCandidateInviteCommandHandler(
        ICandidateInvitationRepository candidateInvitationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<RevokeCandidateInviteCommand>
    {
        public Task<OperationResult> HandleAsync( RevokeCandidateInviteCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                CandidateInvitation? invitation =
                    await candidateInvitationRepository.GetByIdAsync( command.InvitationId );
                if ( invitation is null ||
                     ( invitation.IssuedByAccountId != command.ActorId &&
                       !await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin ) ) )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( invitation.AcceptedAt.HasValue )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                invitation.Revoke( clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}