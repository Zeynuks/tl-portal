using System.ComponentModel.DataAnnotations;

namespace Contracts.ChatDtos
{
    public sealed class ChatMessageNotification
    {
        [Required]
        public Guid ApplicationId { get; init; }

        [Required]
        public Guid MessageId { get; init; }
    }
}