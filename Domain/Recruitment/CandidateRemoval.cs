namespace Domain.Recruitment
{
    public enum CandidateRemoval
    {
        Delete,
        Archive,
        ActiveApplications,
        SharedAccount
    }

    public sealed record CandidateDependencies(
        bool HasOtherProfile,
        bool HasActiveApplications,
        bool HasHistory
    )
    {
        public CandidateRemoval GetRemoval()
        {
            if ( HasOtherProfile )
            {
                return CandidateRemoval.SharedAccount;
            }

            if ( HasActiveApplications )
            {
                return CandidateRemoval.ActiveApplications;
            }

            return HasHistory ? CandidateRemoval.Archive : CandidateRemoval.Delete;
        }
    }
}