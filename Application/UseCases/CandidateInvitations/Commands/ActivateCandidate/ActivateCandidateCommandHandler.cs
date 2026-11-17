using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations.Commands.ActivateCandidate
{
    internal sealed class ActivateCandidateCommandHandler(
        ICandidateInvitationRepository candidateInvitationRepository,
        IUserRepository userRepository,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<ActivateCandidateCommand>
    {
        public Task<OperationResult> HandleAsync( ActivateCandidateCommand command )
        {
            if ( !AccountPassword.TryCreate( command.Password, out AccountPassword? validPassword ) )
            {
                return Task.FromResult( OperationResult.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                DateTime now = clock.GetUtcNow().UtcDateTime;
                CandidateInvitation? invitation =
                    await candidateInvitationRepository.GetByTokenHashAsync( secrets.HashToken( command.Token ) );
                if ( invitation is null || !invitation.IsUsable( now ) )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                if ( !secrets.VerifyCode( command.Token, command.Code, invitation.CodeHash ) )
                {
                    invitation.RecordFailedAttempt( now );
                    await unitOfWork.CommitAsync();

                    return OperationResult.Failure( OperationError.Invalid );
                }

                User? account = await userRepository.GetByIdAsync( invitation.AccountId );
                if ( account is null ||
                     !account.Activate( secrets.HashPassword( account, validPassword ), now ).IsSuccess )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                invitation.Accept( now );
                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}