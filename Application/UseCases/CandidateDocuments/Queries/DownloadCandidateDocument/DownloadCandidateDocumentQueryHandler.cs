using Application.UseCases.Files;
using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Files;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Queries.DownloadCandidateDocument
{
    internal sealed class DownloadCandidateDocumentQueryHandler(
        ICandidateDocumentRepository candidateDocumentRepository,
        IUserRepository userRepository,
        IFileObjectStorage storage
    ) : IQueryHandlerWithResult<DownloadCandidateDocumentQuery, FileDownload>
    {
        public async Task<OperationResult<FileDownload>> HandleAsync(
            DownloadCandidateDocumentQuery query )
        {
            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            Guid? candidateId = await candidateDocumentRepository.GetAccessibleCandidateIdAsync(
                query.CandidateId,
                query.ActorId,
                isAdmin,
                canWrite: false
            );
            if ( candidateId is not { } id )
            {
                return OperationResult<FileDownload>.Failure( OperationError.NotFound );
            }

            StoredFile? file =
                await candidateDocumentRepository.GetFileAsync( id, query.FileId, includeArchived: false );
            if ( file is null )
            {
                return OperationResult<FileDownload>.Failure( OperationError.NotFound );
            }

            StoredFileContent? content = await storage.OpenAsync( file.StorageKey, query.CancellationToken );

            return content is null
                ? OperationResult<FileDownload>.Failure( OperationError.NotFound )
                : OperationResult<FileDownload>.Success(
                    new FileDownload( file.OriginalName, file.MimeType, content )
                );
        }
    }
}