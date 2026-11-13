namespace Contracts.CandidateDocumentDtos
{
    public sealed record CandidateDocumentDto(
        Guid Id,
        string Name,
        string ContentType,
        long SizeBytes,
        string? Label,
        DateTime UploadedAt
    );
}