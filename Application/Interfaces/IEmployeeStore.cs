using Application.UseCases.Employees;
using Domain.Identity;
using Domain.Organization;

namespace Application.Interfaces
{
    public interface IEmployeeStore
    {
        Task<IReadOnlyList<EmployeeResult>> ListAsync( int offset, int limit );
        Task<EmployeeResult?> GetAsync( Guid id );
        Task<(EmployeeProfile Profile, User Account)?> FindAsync( Guid id );
        Task<IReadOnlyDictionary<RoleName, Guid>> GetRolesAsync();
        Task<bool> HasOtherActiveAdminAsync( Guid accountId, Guid adminRoleId );
        Task<IReadOnlyList<Department>> FindManagedDepartmentsAsync( Guid employeeId );
        Task<IReadOnlyList<RefreshSession>> ListUnrevokedSessionsAsync( Guid accountId );
        void Add( EmployeeProfile employee );
    }
}