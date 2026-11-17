using System.ComponentModel.DataAnnotations;

namespace Contracts.DepartmentDtos
{
    public sealed class CreateDepartmentRequest
    {
        [Required]
        public string Name { get; init; } = null!;
    }

    public sealed class UpdateDepartmentRequest
    {
        [Required]
        public string Name { get; init; } = null!;

        public Guid? ManagerEmployeeId { get; init; }
    }

    public sealed class DepartmentDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; } = null!;

        public Guid? ManagerEmployeeId { get; init; }
    }
}