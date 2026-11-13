using Application.UseCases.CandidateDocuments;
using Domain.Files;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateDocumentRepository( TlPortalDbContext db ) : ICandidateDocumentRepository
    {
        public Task<Guid?> GetAccessibleCandidateIdAsync(
            Guid? candidateId,
            Guid actorId,
            bool isAdmin,
            bool canWrite
        )
        {
            IQueryable<Candidate> candidates = db.Candidates.AsNoTracking().Where( candidate =>
                db.Accounts.Any( account => account.Id == candidate.AccountId ) );
            if ( candidateId is not { } id )
            {
                return candidates.Where( candidate => candidate.AccountId == actorId )
                    .Select( candidate => ( Guid? )candidate.Id )
                    .SingleOrDefaultAsync();
            }

            IQueryable<JobApplication> applications = JobApplicationAccess.ForStaff( db, actorId, isAdmin, canWrite );

            return candidates.Where( candidate =>
                    candidate.Id == id &&
                    ( isAdmin || candidate.AccountId == actorId ||
                      applications.Any( application => application.CandidateId == candidate.Id ) ) )
                .Select( candidate => ( Guid? )candidate.Id )
                .SingleOrDefaultAsync();
        }

        public async Task<IReadOnlyList<CandidateDocumentResult>> ListAsync( Guid candidateId, int offset, int limit )
        {
            return await (
                from document in db.CandidateDocuments
                join file in db.StoredFiles on document.FileId equals file.Id
                where document.CandidateId == candidateId
                orderby file.UploadedAt descending, file.Id
                select new CandidateDocumentResult(
                    file.Id,
                    file.OriginalName,
                    file.MimeType,
                    file.SizeBytes,
                    document.DocumentLabel,
                    file.UploadedAt
                )
            ).Skip( offset ).Take( limit ).ToArrayAsync();
        }

        public Task<StoredFile?> GetFileAsync( Guid candidateId, Guid fileId, bool includeArchived )
        {
            IQueryable<StoredFile> files = includeArchived ? db.StoredFiles.IgnoreQueryFilters() : db.StoredFiles;

            return (
                from document in db.CandidateDocuments
                join file in files on document.FileId equals file.Id
                where document.CandidateId == candidateId && document.FileId == fileId
                select file
            ).SingleOrDefaultAsync();
        }

        public async Task<bool> HasOtherReferencesAsync( Guid candidateId, Guid fileId )
        {
            return await db.CandidateDocuments.AnyAsync( document =>
                       document.FileId == fileId && document.CandidateId != candidateId ) ||
                   await db.MessageAttachments.AnyAsync( attachment => attachment.FileId == fileId ) ||
                   await db.EmployeeProfiles.AnyAsync( employee => employee.AvatarFileId == fileId ) ||
                   await db.Candidates.AnyAsync( candidate => candidate.AvatarFileId == fileId );
        }

        public void Add( StoredFile file, CandidateDocument document )
        {
            db.StoredFiles.Add( file );
            db.CandidateDocuments.Add( document );
        }
    }
}