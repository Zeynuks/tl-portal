using Application.UseCases.Employees;
using Application.UseCases.Employees.Commands.CreateEmployee;
using Application.UseCases.Employees.Commands.UpdateEmployee;
using Contracts.EmployeeDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class EmployeeMapper
    {
        public partial CreateEmployeeCommand ToCommand( CreateEmployeeRequest request );

        public partial UpdateEmployeeCommand ToCommand( UpdateEmployeeRequest request, Guid id, Guid actorId );

        public partial EmployeeDto ToDto( EmployeeResult employee );
    }
}