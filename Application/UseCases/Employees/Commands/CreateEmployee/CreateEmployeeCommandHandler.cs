using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Employees.Commands.CreateEmployee
{
    internal sealed class CreateEmployeeCommandHandler( EmployeeService service )
        : ICommandHandlerWithResult<CreateEmployeeCommand, EmployeeResult>
    {
        public Task<OperationResult<EmployeeResult>> HandleAsync( CreateEmployeeCommand command )
        {
            return service.CreateAsync( command );
        }
    }
}