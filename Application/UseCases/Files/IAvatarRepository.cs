using Domain.Files;
using Domain.Organization;
using Domain.Recruitment;

namespace Application.UseCases.Files
{
    public interface IAvatarRepository
    {
        Task<AvatarProfiles> GetActiveProfilesAsync( Guid accountId );
        Task<StoredFile?> GetFileAsync( Guid fileId );
        Task<StoredFile[]> FindUnreferencedAvatarsAsync( Guid accountId, Guid[] fileIds );
        void Add( StoredFile file );
    }

    public sealed record AvatarProfiles( Candidate? Candidate, EmployeeProfile? Employee )
    {
        public bool Exists => Candidate is not null || Employee is not null;
    }
}