namespace Application.UseCases.Chats.Commands.SendChatMessage
{
    public sealed record SendChatMessageCommand( Guid ApplicationId, Guid ActorId, string Body );
}