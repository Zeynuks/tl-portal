namespace Application.UseCases.CandidateDocuments.Commands.UploadCandidateDocument
{
    public sealed record UploadCandidateDocumentCommand(
        Guid? CandidateId,
        Guid ActorId,
        DocumentUpload Upload,
        CancellationToken CancellationToken
    );
}