using Application.UseCases.Files;
using Domain.Files;
using Domain.Identity;
using Domain.Organization;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class AvatarRepository( TlPortalDbContext db ) : IAvatarRepository
    {
        public async Task<AvatarProfiles> GetActiveProfilesAsync( Guid accountId )
        {
            if ( !await db.Accounts.AnyAsync( account =>
                    account.Id == accountId && account.Status == UserStatus.Active ) )
            {
                return new AvatarProfiles( null, null );
            }

            Candidate? candidate =
                await db.Candidates.SingleOrDefaultAsync( profile => profile.AccountId == accountId );
            EmployeeProfile? employee =
                await db.EmployeeProfiles.SingleOrDefaultAsync( profile => profile.AccountId == accountId );

            return new AvatarProfiles( candidate, employee );
        }

        public Task<StoredFile?> GetFileAsync( Guid fileId )
        {
            return db.StoredFiles.SingleOrDefaultAsync( file => file.Id == fileId );
        }

        public Task<StoredFile[]> FindUnreferencedAvatarsAsync( Guid accountId, Guid[] fileIds )
        {
            return db.StoredFiles
                .Where( file =>
                    fileIds.Contains( file.Id ) &&
                    file.UploadedByAccountId == accountId &&
                    file.StorageKey.StartsWith( "avatars/" ) &&
                    !db.CandidateDocuments.Any( document => document.FileId == file.Id ) &&
                    !db.MessageAttachments.Any( attachment => attachment.FileId == file.Id ) &&
                    !db.Candidates.Any( profile => profile.AvatarFileId == file.Id ) &&
                    !db.EmployeeProfiles.Any( profile => profile.AvatarFileId == file.Id )
                )
                .ToArrayAsync();
        }

        public void Add( StoredFile file )
        {
            db.StoredFiles.Add( file );
        }
    }
}