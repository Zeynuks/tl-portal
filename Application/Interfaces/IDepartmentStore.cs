using Domain.Organization;

namespace Application.Interfaces
{
    public interface IDepartmentStore
    {
        Task<IReadOnlyList<Department>> ListAsync( int offset, int limit );
        Task<Department?> FindAsync( Guid id );
        Task<bool> CanManageDepartmentAsync( Guid employeeId, Guid departmentId );
        Task<bool> HasEmployeesOrVacanciesAsync( Guid departmentId );
        void Add( Department department );
        Task<bool> SaveAsync();
    }
}