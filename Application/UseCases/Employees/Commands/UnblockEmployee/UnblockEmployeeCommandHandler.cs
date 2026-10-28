using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Employees.Commands.UnblockEmployee
{
    internal sealed class UnblockEmployeeCommandHandler( EmployeeService service )
        : ICommandHandlerWithResult<UnblockEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( UnblockEmployeeCommand command )
        {
            return service.ChangeStatusAsync( command.Id, command.ActorId, block: false );
        }
    }
}