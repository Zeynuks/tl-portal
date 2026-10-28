using Domain.Organization;

namespace Application.UseCases.Departments
{
    public interface IDepartmentRepository
    {
        Task<Department?> GetByIdAsync( Guid id );
        Task<bool> CanManageDepartmentAsync( Guid employeeId, Guid departmentId );
        Task<bool> HasEmployeesOrVacanciesAsync( Guid departmentId );
        void Add( Department department );
        Task<IReadOnlyList<Department>> FindManagedDepartmentsAsync( Guid employeeId );
    }
}