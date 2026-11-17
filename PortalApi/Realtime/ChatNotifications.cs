using Application.UseCases.Chats;
using Contracts.ChatDtos;
using Microsoft.AspNetCore.SignalR;

namespace PortalApi.Realtime
{
    public sealed class ChatNotifications(
        IChatReadRepository chatReadRepository,
        IHubContext<ChatHub, IChatClient> hub,
        TimeProvider clock,
        ILogger<ChatNotifications> logger
    )
    {
        public async Task PublishMessageAddedAsync(
            Guid applicationId,
            Guid messageId,
            CancellationToken cancellationToken
        )
        {
            try
            {
                IReadOnlyList<Guid> sessions = await chatReadRepository.ListNotificationSessionIdsAsync(
                    applicationId,
                    clock.GetUtcNow().UtcDateTime,
                    cancellationToken
                );
                if ( sessions.Count > 0 )
                {
                    await hub.Clients.Users( sessions.Select( id => id.ToString() ).ToArray() )
                        .MessageAdded(
                            new ChatMessageNotification
                            {
                                ApplicationId = applicationId,
                                MessageId = messageId
                            }
                        );
                }
            }
            catch ( Exception exception ) when ( exception is not OperationCanceledException )
            {
                logger.LogWarning( exception, "Could not notify chat participants after saving a message." );
            }
        }
    }
}