using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Employees.Commands.BlockEmployee
{
    internal sealed class BlockEmployeeCommandHandler( EmployeeService service )
        : ICommandHandlerWithResult<BlockEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( BlockEmployeeCommand command )
        {
            return service.ChangeStatusAsync( command.Id, command.ActorId, block: true );
        }
    }
}