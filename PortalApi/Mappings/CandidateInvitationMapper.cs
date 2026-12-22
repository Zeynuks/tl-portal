using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations;
using Contracts.CandidateInvitationDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class CandidateInvitationMapper
    {
        public partial CreateCandidateInviteCommand ToCommand( CreateCandidateInvitationRequest request, Guid actorId );

        public partial ActivateCandidateCommand ToCommand( ActivateCandidateRequest request );

        public partial CandidateInvitationDto ToDto( InvitationResult invitation );

        public partial InvitationStateDto ToDto( InvitationStateResult result );
    }
}