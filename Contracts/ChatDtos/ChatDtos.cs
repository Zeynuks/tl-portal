using System.ComponentModel.DataAnnotations;

namespace Contracts.ChatDtos
{
    public sealed class SendChatMessageRequest
    {
        [Required]
        public string Body { get; init; } = null!;
    }

    public sealed class MarkChatReadRequest
    {
        public Guid ThroughMessageId { get; init; }
    }

    public sealed class ChatAttachmentDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; } = null!;

        [Required]
        public string ContentType { get; init; } = null!;

        [Required]
        public long SizeBytes { get; init; }
    }

    public sealed class ChatMessageDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid AuthorAccountId { get; init; }

        public string? Body { get; init; }

        [Required]
        public DateTime SentAt { get; init; }

        public IReadOnlyList<ChatAttachmentDto> Attachments { get; init; } = [ ];
    }

    public sealed class ChatParticipantDto
    {
        [Required]
        public Guid AccountId { get; init; }

        public string? FirstName { get; init; }
        public string? LastName { get; init; }
    }

    public sealed class ChatSummaryDto
    {
        [Required]
        public Guid ApplicationId { get; init; }

        public DateTime? LastReadAt { get; init; }

        [Required]
        public int UnreadCount { get; init; }

        public IReadOnlyList<ChatParticipantDto> Participants { get; init; } = [ ];
    }
}