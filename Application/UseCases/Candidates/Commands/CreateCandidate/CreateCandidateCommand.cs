namespace Application.UseCases.Candidates.Commands.CreateCandidate
{
    public sealed record CreateCandidateCommand( string Email, CandidateProfileDetails Details );
}