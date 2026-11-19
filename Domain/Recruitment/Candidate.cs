using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class Candidate : AggregateRoot<Guid>
    {
        public Guid AccountId { get; private set; }
        public PersonName Name { get; private set; }
        private string FirstName => Name.FirstName;
        private string LastName => Name.LastName;
        public string? Phone { get; private set; }
        public string? HhProfileUrl { get; private set; }
        public Guid? AvatarFileId { get; private set; }

        public static Candidate Create(
            Guid accountId,
            PersonName name,
            string? phone,
            string? hhProfileUrl,
            Guid? avatarFileId
        )
        {
            return new Candidate(
                Guid.NewGuid(),
                accountId,
                name.FirstName,
                name.LastName,
                phone,
                hhProfileUrl,
                avatarFileId
            );
        }

        private Candidate(
            Guid id,
            Guid accountId,
            string firstName,
            string lastName,
            string? phone,
            string? hhProfileUrl,
            Guid? avatarFileId
        )
        {
            Id = id;
            AccountId = accountId;
            Name = PersonName.Create( firstName, lastName );
            Phone = phone;
            HhProfileUrl = hhProfileUrl;
            AvatarFileId = avatarFileId;
        }

        public void SetAvatar( Guid? fileId )
        {
            AvatarFileId = fileId;
        }

        public void UpdateProfile( PersonName name, string? phone, string? hhProfileUrl, Guid? avatarFileId )
        {
            Name = name ?? throw new ArgumentNullException( nameof( name ) );
            Phone = phone;
            HhProfileUrl = hhProfileUrl;
            AvatarFileId = avatarFileId;
        }
    }
}