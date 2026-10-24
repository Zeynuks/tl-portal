namespace Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite
{
    public sealed record ResendCandidateInviteCommand( Guid ActorId, Guid InvitationId );
}