using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Commands.UpdateOwnCandidateProfile
{
    internal sealed class UpdateOwnCandidateProfileCommandHandler(
        ICandidateRepository candidates,
        IUserRepository users,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<UpdateOwnCandidateProfileCommand, CandidateResult>
    {
        public async Task<OperationResult<CandidateResult>> HandleAsync( UpdateOwnCandidateProfileCommand command )
        {
            if ( !command.Details.TryGetName( out PersonName? name ) )
            {
                return OperationResult<CandidateResult>.Failure( OperationError.Invalid );
            }

            User? account = await users.GetByIdAsync( command.AccountId );
            Candidate? candidate = await candidates.GetByAccountIdAsync( command.AccountId );
            if ( account?.Status != UserStatus.Active || candidate is null )
            {
                return OperationResult<CandidateResult>.Failure( OperationError.NotFound );
            }

            candidate.UpdateProfile(
                name,
                command.Details.NormalizedPhone,
                command.Details.NormalizedProfileUrl,
                candidate.AvatarFileId
            );
            await unitOfWork.CommitAsync();

            return OperationResult<CandidateResult>.Success( CandidateResult.From( candidate, account ) );
        }
    }
}