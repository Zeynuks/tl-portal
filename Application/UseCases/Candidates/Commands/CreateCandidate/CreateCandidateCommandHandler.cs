using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Commands.CreateCandidate
{
    internal sealed class CreateCandidateCommandHandler(
        ICandidateRepository candidates,
        IUserRepository users,
        IRoleRepository roles,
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
                if ( await users.EmailExistsAsync( email ) )
                {
                    return OperationResult<CandidateResult>.Failure( OperationError.Conflict );
                }

                User account = User.Create( email );
                account.AssignRole( await roles.GetRoleIdAsync( RoleName.Candidate ) );
                Candidate candidate = Candidate.Create(
                    account.Id,
                    name,
                    command.Details.NormalizedPhone,
                    command.Details.NormalizedProfileUrl,
                    null
                );
                users.Add( account );
                candidates.Add( candidate );
                await unitOfWork.CommitAsync();

                return OperationResult<CandidateResult>.Success( CandidateResult.From( candidate, account ) );
            } );
        }
    }
}