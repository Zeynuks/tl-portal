namespace Application.UseCases.Employees.Commands.UpdateEmployee
{
    public sealed record UpdateEmployeeCommand(
        Guid Id,
        Guid ActorId,
        Guid DepartmentId,
        string FirstName,
        string LastName,
        string? Phone,
        IReadOnlyList<string> Roles,
        string? Email,
        string? Password
    );
}