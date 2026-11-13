using Application.CQRSInterfaces;
using Domain.Common;
using Domain.Communication;
using Domain.Files;

namespace Application.UseCases.Chats
{
    internal sealed class ChatMessageWriter(
        IChatThreadRepository chats,
        IChatAttachmentRepository attachments,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
    {
        public Task<OperationResult<ChatMessageResult>> WriteAsync(
            Guid applicationId,
            Guid authorId,
            string? body,
            IReadOnlyList<StoredFile> files
        )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                ChatThread? chat = await chats.GetForParticipantAsync( applicationId, authorId );
                if ( chat is null )
                {
                    return OperationResult<ChatMessageResult>.Failure( OperationError.NotFound );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                DateTime sentAt = now.AddTicks( -( now.Ticks % TimeSpan.TicksPerMicrosecond ) );
                DateTime? last = await chats.GetLastSentAtAsync( applicationId );
                if ( last is { } previous && previous >= sentAt )
                {
                    sentAt = previous.AddTicks( TimeSpan.TicksPerMicrosecond );
                }

                Guid[] ids = files.Select( file => file.Id ).ToArray();
                Result<ChatMessage> sent = chat.Send( authorId, body, ids, sentAt );
                if ( sent.IsFailure )
                {
                    return OperationResult<ChatMessageResult>.Failure( OperationError.Invalid );
                }

                foreach ( StoredFile file in files )
                {
                    attachments.Add( file );
                }

                ChatMessage message = sent.Value();
                chats.Add( message );
                await unitOfWork.CommitAsync();

                return OperationResult<ChatMessageResult>.Success(
                    new ChatMessageResult(
                        message.Id,
                        message.AuthorAccountId,
                        message.Body,
                        message.SentAt,
                        files.OrderBy( file => file.UploadedAt )
                            .ThenBy( file => file.Id )
                            .Select( file =>
                                new ChatAttachmentResult( file.Id, file.OriginalName, file.MimeType, file.SizeBytes ) )
                            .ToArray()
                    )
                );
            } );
        }
    }
}