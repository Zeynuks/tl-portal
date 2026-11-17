using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite
{
    internal sealed class CreateCandidateInviteCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ICandidateRepository candidateRepository,
        InvitationIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult>
    {
        public async Task<OperationResult<InvitationResult>> HandleAsync( CreateCandidateInviteCommand command )
        {
            if ( !EmailAddress.TryCreate( command.Email, out EmailAddress? address ) ||
                 !PersonName.TryCreate( command.FirstName, command.LastName, out PersonName? name ) )
            {
                return OperationResult<InvitationResult>.Failure( OperationError.Invalid );
            }

            OperationResult<Delivery> result = await unitOfWork.InTransactionAsync( async () =>
            {
                if ( await userRepository.EmailExistsAsync( address ) )
                {
                    return OperationResult<Delivery>.Failure( OperationError.Conflict );
                }

                User account = User.Create( address );
                account.AssignRole( await roleRepository.GetRoleIdAsync( RoleName.Candidate ) );
                userRepository.Add( account );
                candidateRepository.Add( Candidate.Create( account.Id, name, null, null, null ) );
                Delivery delivery = issuer.Issue( account, command.ActorId, clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<Delivery>.Success( delivery );
            } );

            return await issuer.SendAsync( result );
        }
    }
}