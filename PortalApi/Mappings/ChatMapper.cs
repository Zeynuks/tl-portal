using Application.UseCases.Chats;
using Contracts.ChatDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class ChatMapper
    {
        public partial ChatMessageDto ToDto( ChatMessageResult message );
        public partial ChatSummaryDto ToDto( ChatSummaryResult summary );
    }
}