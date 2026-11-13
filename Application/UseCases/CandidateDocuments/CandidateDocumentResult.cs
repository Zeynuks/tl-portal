using Domain.Files;

namespace Application.UseCases.CandidateDocuments
{
    public sealed record CandidateDocumentResult(
        Guid Id,
        string Name,
        string ContentType,
        long SizeBytes,
        string? Label,
        DateTime UploadedAt
    )
    {
        public static CandidateDocumentResult From( StoredFile file, string? label )
        {
            return new CandidateDocumentResult(
                file.Id,
                file.OriginalName,
                file.MimeType,
                file.SizeBytes,
                label,
                file.UploadedAt
            );
        }
    }
}