using Domain.Common;

namespace Domain.Recruitment
{
    public sealed record JobApplicationAdvanced(
        Guid ApplicationId,
        Guid CandidateId,
        Guid StageId,
        string StageName,
        int Sequence,
        DateTime OccurredAt
    ) : IDomainEvent;
}