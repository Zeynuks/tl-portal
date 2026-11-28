namespace Contracts.Outbox
{
    public sealed record SendCandidateAdvancementEmailV1(
        Guid ApplicationId,
        Guid CandidateId,
        int Sequence,
        string StageName
    );

    public sealed record DeleteStoredObjectV1( string StorageKey );
}