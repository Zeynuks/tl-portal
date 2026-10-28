using Application;
using Application.Interfaces;
using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Services
{
    internal sealed class DepartmentStore( TlPortalDbContext db, IUnitOfWork unitOfWork ) : IDepartmentStore
    {
        public async Task<IReadOnlyList<Department>> ListAsync( int offset, int limit )
        {
            return await db.Departments.AsNoTracking()
                .OrderBy( department => department.Name )
                .ThenBy( department => department.Id )
                .Skip( offset )
                .Take( limit )
                .ToListAsync();
        }

        public Task<Department?> FindAsync( Guid id )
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

        public async Task<bool> SaveAsync()
        {
            try
            {
                await unitOfWork.CommitAsync();
                return true;
            }
            catch ( DbUpdateConcurrencyException )
            {
                return false;
            }
            catch ( DbUpdateException exception ) when ( exception.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Department_Name" } )
            {
                return false;
            }
        }
    }
}