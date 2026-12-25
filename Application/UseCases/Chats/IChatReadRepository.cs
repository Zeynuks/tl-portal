namespace Application.UseCases.Chats
{
    public interface IChatReadRepository
    {
        Task<ChatSummaryResult?> GetSummaryAsync( Guid applicationId, Guid accountId );
        Task<bool> CanReadAsync( Guid applicationId, Guid accountId );

        Task<bool> IsParticipantAsync( Guid applicationId, Guid accountId );

        Task<IReadOnlyList<Guid>> ListNotificationSessionIdsAsync(
            Guid applicationId,
            DateTime now,
            CancellationToken cancellationToken
        );

        Task<bool> ContainsMessageAsync( Guid applicationId, Guid messageId );

        Task<IReadOnlyList<ChatMessageResult>> ListMessagesAsync(
            Guid applicationId,
            Guid accountId,
            Guid? beforeMessageId,
            int limit
        );
    }
}