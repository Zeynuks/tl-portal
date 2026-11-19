using System.ComponentModel.DataAnnotations;

namespace Contracts.IdentityDtos
{
    public sealed class AvatarDto
    {
        [Required]
        public Guid AvatarFileId { get; init; }
    }
}