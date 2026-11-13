using Application.Interfaces;

namespace Application.UseCases.CandidateDocuments
{
    public sealed record CandidateDocumentDownload( string Name, string ContentType, StoredFileContent Content );
}