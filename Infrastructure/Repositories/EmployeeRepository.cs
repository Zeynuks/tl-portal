using Application.UseCases.Employees;
using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class EmployeeRepository( TlPortalDbContext db ) : IEmployeeRepository
    {
        public Task<EmployeeProfile?> GetByIdAsync( Guid id )
        {
            return db.EmployeeProfiles.SingleOrDefaultAsync( employee => employee.Id == id );
        }

        public Task<Guid?> FindActiveAccountIdAsync( Guid employeeId, RoleName role )
        {
            return ActiveEmployees.WithRole( db, role )
                .Where( employee => employee.Id == employeeId )
                .Select( employee => ( Guid? )employee.AccountId )
                .SingleOrDefaultAsync();
        }

        public void Add( EmployeeProfile employee )
        {
            db.EmployeeProfiles.Add( employee );
        }
    }
}