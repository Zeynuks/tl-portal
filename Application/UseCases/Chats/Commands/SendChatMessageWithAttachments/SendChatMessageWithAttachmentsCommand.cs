using Application.UseCases.Files;

namespace Application.UseCases.Chats.Commands.SendChatMessageWithAttachments
{
    public sealed record SendChatMessageWithAttachmentsCommand(
        Guid ApplicationId,
        Guid ActorId,
        string? Body,
        IReadOnlyList<FileUpload> Files,
        CancellationToken CancellationToken
    )
    {
        public const int MaxFiles = 5;
        public const long MaxTotalBytes = 20 * 1024 * 1024;
    }
}