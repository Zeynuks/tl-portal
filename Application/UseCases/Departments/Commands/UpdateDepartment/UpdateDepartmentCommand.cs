namespace Application.UseCases.Departments.Commands.UpdateDepartment
{
    public sealed record UpdateDepartmentCommand( Guid Id, string Name, Guid? ManagerEmployeeId );
}