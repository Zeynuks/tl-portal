namespace Application.UseCases.Chats.Queries.DownloadChatAttachment
{
    public sealed record DownloadChatAttachmentQuery(
        Guid ApplicationId,
        Guid MessageId,
        Guid FileId,
        Guid ActorId,
        CancellationToken CancellationToken
    );
}