namespace Application.UseCases.Chats
{
    public interface IChatReadRepository
    {
        Task<ChatSummaryResult?> GetSummaryAsync( Guid applicationId, Guid accountId );
        Task<bool> IsParticipantAsync( Guid applicationId, Guid accountId );
        Task<bool> ContainsMessageAsync( Guid applicationId, Guid messageId );

        Task<IReadOnlyList<ChatMessageResult>> ListMessagesAsync(
            Guid applicationId,
            Guid accountId,
            Guid? beforeMessageId,
            int limit
        );
    }
}