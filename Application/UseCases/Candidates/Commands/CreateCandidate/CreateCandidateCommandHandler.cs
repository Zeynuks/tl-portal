using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Commands.CreateCandidate
{
    internal sealed class CreateCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<CreateCandidateCommand, CandidateResult>
    {
        public Task<OperationResult<CandidateResult>> HandleAsync( CreateCandidateCommand command )
        {
            if ( !EmailAddress.TryCreate( command.Email, out EmailAddress? email ) ||
                 !command.Details.TryGetName( out PersonName? name ) )
            {
                return Task.FromResult( OperationResult<CandidateResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await userRepository.EmailExistsAsync( email ) )
                {
                    return OperationResult<CandidateResult>.Failure( OperationError.Conflict );
                }

                User account = User.Create( email );
                account.AssignRole( await roleRepository.GetRoleIdAsync( RoleName.Candidate ) );
                Candidate candidate = Candidate.Create(
                    account.Id,
                    name,
                    command.Details.NormalizedPhone,
                    command.Details.NormalizedProfileUrl,
                    null
                );
                userRepository.Add( account );
                candidateRepository.Add( candidate );
                await unitOfWork.CommitAsync();

                return OperationResult<CandidateResult>.Success(
                    CandidateResult.From( candidate, account ) with { CanInvite = true }
                );
            } );
        }
    }
}