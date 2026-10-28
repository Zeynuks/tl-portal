using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations.Commands.ActivateCandidate
{
    internal sealed class ActivateCandidateCommandHandler(
        ICandidateInvitationRepository invitations,
        IUserRepository users,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<ActivateCandidateCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ActivateCandidateCommand command )
        {
            if ( !AccountPassword.TryCreate( command.Password, out AccountPassword? validPassword ) )
            {
                return Task.FromResult( OperationResult<bool>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                DateTime now = clock.GetUtcNow().UtcDateTime;
                CandidateInvitation? invitation =
                    await invitations.GetByTokenHashAsync( secrets.HashToken( command.Token ) );
                if ( invitation is null || !invitation.IsUsable( now ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                if ( !secrets.VerifyCode( command.Token, command.Code, invitation.CodeHash ) )
                {
                    invitation.RecordFailedAttempt( now );
                    await unitOfWork.CommitAsync();

                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                User? account = await users.GetByIdAsync( invitation.AccountId );
                if ( account is null ||
                     !account.Activate( secrets.HashPassword( account, validPassword ), now ).IsSuccess )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                invitation.Accept( now );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}