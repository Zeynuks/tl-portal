namespace Application.UseCases.Employees.Commands.ArchiveEmployee
{
    public sealed record ArchiveEmployeeCommand( Guid Id, Guid ActorId );
}