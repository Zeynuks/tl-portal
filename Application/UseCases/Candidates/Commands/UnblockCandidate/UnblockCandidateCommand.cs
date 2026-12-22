namespace Application.UseCases.Candidates.Commands.UnblockCandidate
{
    public sealed record UnblockCandidateCommand( Guid Id, Guid ActorId );
}