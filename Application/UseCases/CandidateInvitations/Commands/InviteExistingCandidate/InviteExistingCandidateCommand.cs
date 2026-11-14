namespace Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate
{
    public sealed record InviteExistingCandidateCommand( Guid ActorId, Guid CandidateId );
}