using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Employees.Commands.UpdateEmployee
{
    internal sealed class UpdateEmployeeCommandHandler( EmployeeService service )
        : ICommandHandlerWithResult<UpdateEmployeeCommand, EmployeeResult>
    {
        public Task<OperationResult<EmployeeResult>> HandleAsync( UpdateEmployeeCommand command )
        {
            return service.UpdateAsync( command );
        }
    }
}