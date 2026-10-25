using System.ComponentModel.DataAnnotations;

namespace Contracts.DepartmentDtos
{
    public sealed record CreateDepartmentRequest( [Required] string Name );

    public sealed record UpdateDepartmentRequest( [Required] string Name, Guid? ManagerEmployeeId );

    public sealed record DepartmentDto( Guid Id, string Name, Guid? ManagerEmployeeId );
}