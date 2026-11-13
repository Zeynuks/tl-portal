using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Files;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Queries.DownloadCandidateDocument
{
    internal sealed class DownloadCandidateDocumentQueryHandler(
        ICandidateDocumentRepository documents,
        IUserRepository users,
        IFileObjectStorage storage
    ) : IQueryHandlerWithResult<DownloadCandidateDocumentQuery, CandidateDocumentDownload>
    {
        public async Task<OperationResult<CandidateDocumentDownload>> HandleAsync(
            DownloadCandidateDocumentQuery query )
        {
            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            Guid? candidateId = await documents.GetAccessibleCandidateIdAsync(
                query.CandidateId,
                query.ActorId,
                isAdmin,
                canWrite: false
            );
            if ( candidateId is not { } id )
            {
                return OperationResult<CandidateDocumentDownload>.Failure( OperationError.NotFound );
            }

            StoredFile? file = await documents.GetFileAsync( id, query.FileId, includeArchived: false );
            if ( file is null )
            {
                return OperationResult<CandidateDocumentDownload>.Failure( OperationError.NotFound );
            }

            StoredFileContent? content = await storage.OpenAsync( file.StorageKey, query.CancellationToken );

            return content is null
                ? OperationResult<CandidateDocumentDownload>.Failure( OperationError.NotFound )
                : OperationResult<CandidateDocumentDownload>.Success(
                    new CandidateDocumentDownload( file.OriginalName, file.MimeType, content )
                );
        }
    }
}