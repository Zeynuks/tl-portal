using Domain.Organization;

namespace Application.UseCases.Employees
{
    public interface IEmployeeRepository
    {
        Task<EmployeeProfile?> GetByIdAsync( Guid id );
        void Add( EmployeeProfile employee );
    }
}