namespace Application.UseCases.Candidates.Commands.UpdateOwnCandidateProfile
{
    public sealed record UpdateOwnCandidateProfileCommand( Guid AccountId, CandidateProfileDetails Details );
}