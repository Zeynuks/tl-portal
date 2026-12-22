using Application.UseCases.Employees;

namespace Application.UseCases.Departments
{
    public interface IDepartmentReadRepository
    {
        Task<IReadOnlyList<DepartmentResult>> ListAsync( int offset, int limit );
        Task<DepartmentResult?> GetByIdAsync( Guid id );

        Task<DepartmentOptionResult[]> ListOptionsAsync();

        Task<EmployeeOptionResult[]?> ListHiringManagersAsync( Guid departmentId );
    }
}