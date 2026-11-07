using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Foundation.Database.Seeding
{
    internal static class ApplicationSourceSeeder
    {
        private static readonly (string Code, string Name)[] _defaults =
        [
            ( "hh", "hh.ru" ),
            ( "referral", "Рекомендация" ),
            ( "linkedin", "LinkedIn" ),
            ( "other", "Другое" )
        ];

        internal static void Seed( TlPortalDbContext db )
        {
            if ( !db.Database.GetAppliedMigrations().Any() )
            {
                return;
            }

            List<string> codes = db.ApplicationSources.Select( source => source.Code ).ToList();
            AddMissing( db, codes );
            db.SaveChanges();
        }

        internal static async Task SeedAsync( TlPortalDbContext db, CancellationToken cancellationToken )
        {
            IEnumerable<string> appliedMigrations = await db.Database.GetAppliedMigrationsAsync( cancellationToken );
            if ( !appliedMigrations.Any() )
            {
                return;
            }

            List<string> codes = await db.ApplicationSources.Select( source => source.Code )
                .ToListAsync( cancellationToken );
            AddMissing( db, codes );
            await db.SaveChangesAsync( cancellationToken );
        }

        private static void AddMissing( TlPortalDbContext db, IReadOnlyCollection<string> codes )
        {
            db.ApplicationSources.AddRange( _defaults
                .Where( item => !codes.Contains( item.Code ) )
                .Select( item => ApplicationSource.Create( item.Code, item.Name ) ) );
        }
    }
}