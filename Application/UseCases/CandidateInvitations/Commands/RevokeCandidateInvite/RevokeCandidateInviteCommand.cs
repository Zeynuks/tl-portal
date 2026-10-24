namespace Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite
{
    public sealed record RevokeCandidateInviteCommand( Guid ActorId, Guid InvitationId );
}