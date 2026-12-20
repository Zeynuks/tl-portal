using System.ComponentModel.DataAnnotations;

namespace Contracts.EmployeeDtos
{
    public sealed class EmployeeOptionDto
    {
        [Required]
        public Guid EmployeeId { get; init; }

        [Required]
        public string DisplayName { get; init; } = null!;
    }
}