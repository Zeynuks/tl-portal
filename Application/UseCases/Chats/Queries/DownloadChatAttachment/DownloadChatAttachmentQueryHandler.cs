using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Files;
using Domain.Files;

namespace Application.UseCases.Chats.Queries.DownloadChatAttachment
{
    internal sealed class DownloadChatAttachmentQueryHandler(
        IChatAttachmentRepository chatAttachmentRepository,
        IFileObjectStorage storage
    ) : IQueryHandlerWithResult<DownloadChatAttachmentQuery, FileDownload>
    {
        public async Task<OperationResult<FileDownload>> HandleAsync( DownloadChatAttachmentQuery query )
        {
            StoredFile? file = await chatAttachmentRepository.GetForParticipantAsync(
                query.ApplicationId,
                query.MessageId,
                query.FileId,
                query.ActorId
            );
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