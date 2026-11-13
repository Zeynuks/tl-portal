using Domain.Files;

namespace Application.UseCases.CandidateDocuments
{
    public interface ICandidateDocumentRepository
    {
        Task<Guid?> GetAccessibleCandidateIdAsync( Guid? candidateId, Guid actorId, bool isAdmin, bool canWrite );
        Task<IReadOnlyList<CandidateDocumentResult>> ListAsync( Guid candidateId, int offset, int limit );
        Task<StoredFile?> GetFileAsync( Guid candidateId, Guid fileId, bool includeArchived );
        Task<bool> HasOtherReferencesAsync( Guid candidateId, Guid fileId );
        void Add( StoredFile file, CandidateDocument document );
    }
}