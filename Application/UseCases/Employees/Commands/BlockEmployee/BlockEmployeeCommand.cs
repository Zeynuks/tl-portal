namespace Application.UseCases.Employees.Commands.BlockEmployee
{
    public sealed record BlockEmployeeCommand( Guid Id, Guid ActorId );
}