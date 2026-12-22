namespace Application.UseCases.Candidates.Commands.RemoveCandidate
{
    public sealed record RemoveCandidateCommand( Guid Id, Guid ActorId, bool Archive );
}