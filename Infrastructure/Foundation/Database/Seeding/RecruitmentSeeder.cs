using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Foundation.Database.Seeding
{
    internal static class RecruitmentSeeder
    {
        private static readonly (string Code, string Name)[] _sources =
        [
            ( "hh", "hh.ru" ),
            ( "referral", "Рекомендация" ),
            ( "linkedin", "LinkedIn" ),
            ( "other", "Другое" )
        ];

        private static readonly (string Code, string Name)[] _rejectionReasons =
        [
            ( "requirements", "Несоответствие требованиям" ),
            ( "candidate-withdrew", "Кандидат отказался" ),
            ( "other", "Другая причина" )
        ];

        internal static void Seed( TlPortalDbContext db )
        {
            if ( !db.Database.GetAppliedMigrations().Any() )
            {
                return;
            }

            List<string> codes = db.ApplicationSources.Select( source => source.Code ).ToList();
            AddMissing( db, codes, db.RejectionReasons.Select( reason => reason.Code ).ToList() );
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
            List<string> reasons =
                await db.RejectionReasons.Select( reason => reason.Code ).ToListAsync( cancellationToken );
            AddMissing( db, codes, reasons );
            await db.SaveChangesAsync( cancellationToken );
        }

        private static void AddMissing( TlPortalDbContext db,
            IReadOnlyCollection<string> codes,
            IReadOnlyCollection<string> reasons
        )
        {
            db.ApplicationSources.AddRange( _sources
                .Where( item => !codes.Contains( item.Code ) )
                .Select( item => ApplicationSource.Create( item.Code, item.Name ) ) );
            db.RejectionReasons.AddRange( _rejectionReasons
                .Where( item => !reasons.Contains( item.Code ) )
                .Select( item => RejectionReason.Create( item.Code, item.Name ) ) );
        }
    }
}