using System.ComponentModel.DataAnnotations;

namespace Contracts.EmployeeDtos
{
    public sealed record CreateEmployeeRequest(
        Guid DepartmentId,
        [Required][EmailAddress][StringLength( 254 )]
        string Email,
        [Required][StringLength( 128, MinimumLength = 12 )]
        string Password,
        [Required][StringLength( 120 )] string FirstName,
        [Required][StringLength( 120 )] string LastName,
        string? Phone,
        [Required] IReadOnlyList<string> Roles
    );

    public sealed record UpdateEmployeeRequest(
        Guid DepartmentId,
        [Required][StringLength( 120 )] string FirstName,
        [Required][StringLength( 120 )] string LastName,
        string? Phone,
        [Required] IReadOnlyList<string> Roles
    );

    public sealed record EmployeeDto(
        Guid Id,
        Guid AccountId,
        Guid DepartmentId,
        string FirstName,
        string LastName,
        string Email,
        string? Phone,
        Guid? AvatarFileId,
        string Status,
        IReadOnlyList<string> Roles
    );
}