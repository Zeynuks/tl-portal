using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Employees.Commands.ArchiveEmployee
{
    internal sealed class ArchiveEmployeeCommandHandler( EmployeeService service )
        : ICommandHandlerWithResult<ArchiveEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchiveEmployeeCommand command )
        {
            return service.ArchiveAsync( command.Id, command.ActorId );
        }
    }
}