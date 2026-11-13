namespace Application.UseCases.CandidateDocuments.Queries.DownloadCandidateDocument
{
    public sealed record DownloadCandidateDocumentQuery(
        Guid? CandidateId,
        Guid ActorId,
        Guid FileId,
        CancellationToken CancellationToken
    );
}