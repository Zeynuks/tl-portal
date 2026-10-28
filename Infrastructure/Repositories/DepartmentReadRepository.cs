using Application.UseCases.Departments;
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
    }
}