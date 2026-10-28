namespace Application.UseCases.Employees.Commands.CreateEmployee
{
    public sealed record CreateEmployeeCommand(
        Guid DepartmentId,
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? Phone,
        IReadOnlyList<string> Roles
    );
}