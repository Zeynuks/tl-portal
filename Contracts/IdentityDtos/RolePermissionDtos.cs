using System.ComponentModel.DataAnnotations;

namespace Contracts.IdentityDtos
{
    public sealed class RolePermissionCatalogDto
    {
        public IReadOnlyList<RoleGrantsDto> Roles { get; init; } = [ ];
        public IReadOnlyList<PermissionDto> Permissions { get; init; } = [ ];
    }

    public sealed class RoleGrantsDto
    {
        [Required]
        public string Code { get; init; } = null!;

        public IReadOnlyList<string> Permissions { get; init; } = [ ];
    }

    public sealed class PermissionDto
    {
        [Required]
        public string Code { get; init; } = null!;

        public string? Description { get; init; }
        public IReadOnlyList<string> EligibleRoles { get; init; } = [ ];
    }
}