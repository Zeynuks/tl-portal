using Domain.Identity;
using Domain.Organization;

namespace Application.UseCases.Employees
{
    public interface IEmployeeRepository
    {
        Task<EmployeeProfile?> GetByIdAsync( Guid id );
        Task<Guid?> FindActiveAccountIdAsync( Guid employeeId, RoleName role );
        void Add( EmployeeProfile employee );
    }
}