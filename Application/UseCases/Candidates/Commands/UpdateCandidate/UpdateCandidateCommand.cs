namespace Application.UseCases.Candidates.Commands.UpdateCandidate
{
    public sealed record UpdateCandidateCommand( Guid CandidateId, CandidateProfileDetails Details );
}