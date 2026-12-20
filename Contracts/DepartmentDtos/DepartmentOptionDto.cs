using System.ComponentModel.DataAnnotations;

namespace Contracts.DepartmentDtos
{
    public sealed class DepartmentOptionDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; } = null!;
    }
}