namespace Application.UseCases.CandidateInvitations.Commands.ActivateCandidate
{
    public sealed record ActivateCandidateCommand( string Token, string Code, string Password );
}