using Application.UseCases.Departments;
using Application.UseCases.Departments.Commands.CreateDepartment;
using Application.UseCases.Departments.Commands.UpdateDepartment;
using Contracts.DepartmentDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class DepartmentMapper
    {
        public partial CreateDepartmentCommand ToCommand( CreateDepartmentRequest request );

        public partial UpdateDepartmentCommand ToCommand( UpdateDepartmentRequest request, Guid id );

        public partial DepartmentDto ToDto( DepartmentResult department );
    }
}