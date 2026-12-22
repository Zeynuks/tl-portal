using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Commands.UpdateCandidate
{
    internal sealed class UpdateCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUserRepository userRepository,
        ICandidateReadRepository candidateReadRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<UpdateCandidateCommand, CandidateResult>
    {
        public async Task<OperationResult<CandidateResult>> HandleAsync( UpdateCandidateCommand command )
        {
            if ( !command.Details.TryGetName( out PersonName? name ) )
            {
                return OperationResult<CandidateResult>.Failure( OperationError.Invalid );
            }

            Candidate? candidate = await candidateRepository.GetByIdAsync( command.CandidateId );
            User? account = candidate is null ? null : await userRepository.GetByIdAsync( candidate.AccountId );
            if ( candidate is null || account is null )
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

            CandidateResult? updated = await candidateReadRepository.GetByIdAsync( candidate.Id );

            return updated is null
                ? OperationResult<CandidateResult>.Failure( OperationError.NotFound )
                : OperationResult<CandidateResult>.Success( updated );
        }
    }
}