using System.ComponentModel.DataAnnotations;

namespace Contracts.ChatDtos
{
    public sealed record SendChatMessageRequest( [Required] string Body );

    public sealed record MarkChatReadRequest( Guid ThroughMessageId );

    public sealed record ChatMessageDto( Guid Id, Guid AuthorAccountId, string? Body, DateTime SentAt );

    public sealed record ChatParticipantDto( Guid AccountId, string? FirstName, string? LastName );

    public sealed record ChatSummaryDto(
        Guid ApplicationId,
        DateTime? LastReadAt,
        int UnreadCount,
        IReadOnlyList<ChatParticipantDto> Participants
    );
}