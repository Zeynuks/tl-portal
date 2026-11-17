using Contracts.ChatDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PortalApi.Realtime
{
    public interface IChatClient
    {
        Task MessageAdded( ChatMessageNotification notification );
    }

    [Authorize]
    public sealed class ChatHub : Hub<IChatClient>
    {
        internal const string _path = "/hubs/chat";
    }
}