using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Files;
using Domain.Files;

namespace Application.UseCases.Chats.Commands.SendChatMessageWithAttachments
{
    internal sealed class SendChatMessageWithAttachmentsCommandHandler(
        IChatReadRepository chatReadRepository,
        IFileObjectStorage storage,
        ChatMessageWriter writer,
        TimeProvider clock
    ) : ICommandHandlerWithResult<SendChatMessageWithAttachmentsCommand, ChatMessageResult>
    {
        public async Task<OperationResult<ChatMessageResult>> HandleAsync(
            SendChatMessageWithAttachmentsCommand command )
        {
            if ( command.Files.Count is < 1 or > SendChatMessageWithAttachmentsCommand.MaxFiles ||
                 command.Files.Any( file => file.Length is < 1 or > FileUpload.MaxBytes ) ||
                 command.Files.Sum( file => file.Length ) > SendChatMessageWithAttachmentsCommand.MaxTotalBytes )
            {
                return OperationResult<ChatMessageResult>.Failure( OperationError.Invalid );
            }

            if ( !await chatReadRepository.IsParticipantAsync( command.ApplicationId, command.ActorId ) )
            {
                return OperationResult<ChatMessageResult>.Failure( OperationError.NotFound );
            }

            List<(FileUpload Upload, StoredFile File)> prepared = [ ];
            DateTime now = clock.GetUtcNow().UtcDateTime;
            foreach ( FileUpload file in command.Files )
            {
                FileUploadMetadata? metadata = await file.ReadMetadataAsync( command.CancellationToken );
                if ( metadata is null )
                {
                    return OperationResult<ChatMessageResult>.Failure( OperationError.Invalid );
                }

                StoredFile storedFile = StoredFile.Register(
                    $"chat/{Guid.NewGuid():N}",
                    metadata.Name,
                    metadata.ContentType,
                    file.Length,
                    command.ActorId,
                    now
                );
                prepared.Add( ( file, storedFile ) );
            }

            List<StoredFile> uploaded = [ ];
            try
            {
                foreach ( ( FileUpload upload, StoredFile file ) in prepared )
                {
                    uploaded.Add( file );
                    await storage.UploadAsync(
                        file.StorageKey,
                        upload.Content,
                        file.MimeType,
                        command.CancellationToken
                    );
                }
            }
            catch
            {
                await DeleteAsync( uploaded );
                throw;
            }

            OperationResult<ChatMessageResult> result;
            try
            {
                result = await writer.WriteAsync(
                    command.ApplicationId,
                    command.ActorId,
                    string.IsNullOrWhiteSpace( command.Body ) ? null : command.Body,
                    uploaded
                );
            }
            catch ( WriteConflictException )
            {
                await DeleteAsync( uploaded );
                throw;
            }

            if ( result.Error is not null )
            {
                await DeleteAsync( uploaded );
            }

            return result;
        }

        private async Task DeleteAsync( IReadOnlyList<StoredFile> uploaded )
        {
            foreach ( StoredFile file in uploaded )
            {
                await storage.DeleteAsync( file.StorageKey, CancellationToken.None );
            }
        }
    }
}