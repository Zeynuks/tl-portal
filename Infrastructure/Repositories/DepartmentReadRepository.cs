using Application.UseCases.Departments;
using Application.UseCases.Employees;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class DepartmentReadRepository( TlPortalDbContext db ) : IDepartmentReadRepository
    {
        public async Task<IReadOnlyList<DepartmentResult>> ListAsync( int offset, int limit )
        {
            return await db.Departments.AsNoTracking()
                .OrderBy( department => department.Name )
                .ThenBy( department => department.Id )
                .Skip( offset )
                .Take( limit )
                .Select( department =>
                    new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId ) )
                .ToListAsync();
        }

        public Task<DepartmentResult?> GetByIdAsync( Guid id )
        {
            return db.Departments.AsNoTracking()
                .Where( department => department.Id == id )
                .Select( department =>
                    new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId ) )
                .SingleOrDefaultAsync();
        }

        public Task<DepartmentOptionResult[]> ListOptionsAsync()
        {
            return db.Departments
                .OrderBy( item => item.Name )
                .ThenBy( item => item.Id )
                .Select( item => new DepartmentOptionResult( item.Id, item.Name ) )
                .ToArrayAsync();
        }

        public async Task<EmployeeOptionResult[]?> ListHiringManagersAsync( Guid departmentId )
        {
            if ( !await db.Departments.AnyAsync( item => item.Id == departmentId ) )
            {
                return null;
            }

            return await db.EmployeeProfiles
                .Where( employee => employee.DepartmentId == departmentId &&
                    db.Accounts.Any( account => account.Id == employee.AccountId && account.Status == UserStatus.Active ) )
                .OrderBy( employee => EF.Property<string>( employee, "LastName" ) )
                .ThenBy( employee => EF.Property<string>( employee, "FirstName" ) )
                .ThenBy( employee => employee.Id )
                .Select( employee => new EmployeeOptionResult(
                    employee.Id,
                    EF.Property<string>( employee, "FirstName" ) + " " + EF.Property<string>( employee, "LastName" )
                ) )
                .ToArrayAsync();
        }
    }
}