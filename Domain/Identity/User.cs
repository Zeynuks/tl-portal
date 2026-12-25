using Domain.Common;

namespace Domain.Identity
{
    public sealed class User : AggregateRoot<Guid>, ISoftDeletable
    {
        private readonly List<AccountRole> _roles = [ ];

        public IReadOnlyCollection<AccountRole> Roles => _roles.AsReadOnly();

        public EmailAddress Email { get; private set; }
        public string? PasswordHash { get; private set; }
        public UserStatus Status { get; private set; } = UserStatus.Invited;
        public DateTime? ActivatedAt { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        public static User Create( EmailAddress email )
        {
            return new User( Guid.NewGuid(), email );
        }

        private User(
            Guid id,
            EmailAddress email
        )
        {
            Id = id;
            Email = email ?? throw new ArgumentNullException( nameof( email ) );
        }

        public Result Activate( string passwordHash, DateTime now )
        {
            if ( Status != UserStatus.Invited || DeletedAt is not null || string.IsNullOrWhiteSpace( passwordHash ) )
            {
                return Result.Failure( "Учётная запись не может быть активирована." );
            }

            PasswordHash = passwordHash;
            ActivatedAt = now;
            Status = UserStatus.Active;

            return Result.Success();
        }

        public void UpdateCredentials( EmailAddress email, string? passwordHash )
        {
            Email = email;
            PasswordHash = passwordHash ?? PasswordHash;
        }

        public Result Block()
        {
            if ( Status != UserStatus.Active || DeletedAt is not null )
            {
                return Result.Failure( "Заблокировать можно только активную учётную запись." );
            }

            Status = UserStatus.Blocked;

            return Result.Success();
        }

        public Result Unblock()
        {
            if ( Status != UserStatus.Blocked || DeletedAt is not null )
            {
                return Result.Failure( "Разблокировать можно только заблокированную учётную запись." );
            }

            Status = UserStatus.Active;

            return Result.Success();
        }

        public void Archive( DateTime now )
        {
            DeletedAt ??= now;
        }

        public Result AssignRole( Guid roleId )
        {
            if ( roleId == Guid.Empty )
            {
                return Result.Failure( "Укажите идентификатор роли." );
            }

            if ( _roles.Any( item => item.RoleId == roleId ) )
            {
                return Result.Success();
            }

            _roles.Add( new AccountRole( Id, roleId ) );
            return Result.Success();
        }

        public void RemoveRole( Guid roleId )
        {
            _roles.RemoveAll( item => item.RoleId == roleId );
        }
    }
}