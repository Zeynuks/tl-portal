namespace Application.UseCases.Chats.Queries.ListChatMessages
{
    public sealed record ListChatMessagesQuery(
        Guid ApplicationId,
        Guid ActorId,
        Guid? BeforeMessageId,
        int Limit
    );
}