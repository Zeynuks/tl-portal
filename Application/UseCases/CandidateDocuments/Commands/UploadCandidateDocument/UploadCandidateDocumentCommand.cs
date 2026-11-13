using Application.UseCases.Files;

namespace Application.UseCases.CandidateDocuments.Commands.UploadCandidateDocument
{
    public sealed record UploadCandidateDocumentCommand(
        Guid? CandidateId,
        Guid ActorId,
        FileUpload Upload,
        string? Label,
        CancellationToken CancellationToken
    );
}