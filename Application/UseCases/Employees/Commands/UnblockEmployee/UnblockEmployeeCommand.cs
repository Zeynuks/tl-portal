namespace Application.UseCases.Employees.Commands.UnblockEmployee
{
    public sealed record UnblockEmployeeCommand( Guid Id, Guid ActorId );
}