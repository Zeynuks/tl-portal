namespace Application.UseCases.Chats
{
    public sealed record ChatMessageResult( Guid Id, Guid AuthorAccountId, string? Body, DateTime SentAt );

    public sealed record ChatParticipantResult( Guid AccountId, string? FirstName, string? LastName );

    public sealed record ChatSummaryResult(
        Guid ApplicationId,
        DateTime? LastReadAt,
        int UnreadCount,
        IReadOnlyList<ChatParticipantResult> Participants
    );
}