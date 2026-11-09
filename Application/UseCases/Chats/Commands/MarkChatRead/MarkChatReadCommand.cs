namespace Application.UseCases.Chats.Commands.MarkChatRead
{
    public sealed record MarkChatReadCommand( Guid ApplicationId, Guid ActorId, Guid ThroughMessageId );
}