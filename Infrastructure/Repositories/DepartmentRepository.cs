using Application.UseCases.Departments;
using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class DepartmentRepository( TlPortalDbContext db ) : IDepartmentRepository
    {
        public Task<Department?> GetByIdAsync( Guid id )
        {
            return db.Departments.SingleOrDefaultAsync( department => department.Id == id );
        }

        public Task<bool> CanManageDepartmentAsync( Guid employeeId, Guid departmentId )
        {
            return (
                from employee in db.EmployeeProfiles
                join account in db.Accounts on employee.AccountId equals account.Id
                where employee.Id == employeeId && employee.DepartmentId == departmentId &&
                      account.Status == UserStatus.Active
                select employee.Id
            ).AnyAsync();
        }

        public async Task<bool> HasEmployeesOrVacanciesAsync( Guid departmentId )
        {
            return await db.EmployeeProfiles.AnyAsync( employee =>
                       employee.DepartmentId == departmentId &&
                       db.Accounts.Any( account => account.Id == employee.AccountId ) ) ||
                   await db.Vacancies.AnyAsync( vacancy => vacancy.DepartmentId == departmentId );
        }

        public void Add( Department department )
        {
            db.Departments.Add( department );
        }

        public async Task<IReadOnlyList<Department>> FindManagedDepartmentsAsync( Guid employeeId )
        {
            return await db.Departments.Where( department => department.ManagerEmployeeId == employeeId ).ToListAsync();
        }
    }
}