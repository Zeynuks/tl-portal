using Domain.Common;

namespace Domain.Organization
{
    public sealed class EmployeeProfile : Entity<Guid>
    {
        public Guid AccountId { get; private set; }
        public Guid DepartmentId { get; private set; }
        public PersonName Name { get; private set; }
        private string FirstName => Name.FirstName;
        private string LastName => Name.LastName;
        public string? Phone { get; private set; }
        public Guid? AvatarFileId { get; private set; }

        public static EmployeeProfile Create(
            Guid accountId,
            Guid departmentId,
            PersonName name,
            string? phone,
            Guid? avatarFileId
        )
        {
            return new EmployeeProfile(
                Guid.NewGuid(),
                accountId,
                departmentId,
                name.FirstName,
                name.LastName,
                phone?.Trim(),
                avatarFileId
            );
        }

        public void SetAvatar( Guid? fileId )
        {
            AvatarFileId = fileId;
        }

        public void Update( Guid departmentId, PersonName name, string? phone )
        {
            DepartmentId = departmentId;
            Name = name;
            Phone = phone?.Trim();
        }

        private EmployeeProfile(
            Guid id,
            Guid accountId,
            Guid departmentId,
            string firstName,
            string lastName,
            string? phone,
            Guid? avatarFileId
        )
        {
            Id = id;
            AccountId = accountId;
            DepartmentId = departmentId;
            Name = PersonName.Create( firstName, lastName );
            Phone = phone;
            AvatarFileId = avatarFileId;
        }
    }
}