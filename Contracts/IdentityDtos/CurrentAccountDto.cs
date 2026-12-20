using System.ComponentModel.DataAnnotations;

namespace Contracts.IdentityDtos
{
    public sealed class CurrentAccountDto
    {
        [Required]
        public Guid AccountId { get; init; }

        [Required]
        public string DisplayName { get; init; } = null!;

        [Required]
        public string[] Roles { get; init; } = [ ];

        [Required]
        public string[] Permissions { get; init; } = [ ];
    }
}