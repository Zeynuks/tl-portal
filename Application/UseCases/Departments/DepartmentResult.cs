namespace Application.UseCases.Departments
{
    public sealed record DepartmentResult( Guid Id, string Name, Guid? ManagerEmployeeId );
}