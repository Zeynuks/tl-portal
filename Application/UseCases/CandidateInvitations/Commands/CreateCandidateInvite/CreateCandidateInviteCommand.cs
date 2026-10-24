namespace Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite
{
    public sealed record CreateCandidateInviteCommand( Guid ActorId, string Email, string FirstName, string LastName );
}