using Application.UseCases.JobApplications;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class ApplicationSourceRepository( TlPortalDbContext db ) : IApplicationSourceRepository
    {
        public Task<bool> ExistsAsync( Guid id )
        {
            return db.ApplicationSources.AnyAsync( source => source.Id == id );
        }

        public async Task<IReadOnlyList<ApplicationSourceResult>> ListAsync()
        {
            return await db.ApplicationSources.OrderBy( source => source.Name )
                .ThenBy( source => source.Id )
                .Select( source => new ApplicationSourceResult( source.Id, source.Code, source.Name ) )
                .ToArrayAsync();
        }
    }
}