using Domain.Common;

namespace Domain.Identity
{
    public sealed class Role : Entity<Guid>
    {
        private readonly List<RolePermission> _permissions = [ ];

        public IReadOnlyCollection<RolePermission> Permissions => _permissions.AsReadOnly();

        public RoleName Code { get; private set; }
        public string Name { get; private set; }

        public static Role Create( RoleName code )
        {
            if ( !Enum.IsDefined( code ) )
            {
                throw new ArgumentOutOfRangeException( nameof( code ) );
            }

            return new Role( Guid.NewGuid(), code, code.ToString() );
        }

        private Role(
            Guid id,
            RoleName code,
            string name
        )
        {
            Id = id;
            Code = code;
            Name = name;
        }

        public Result GrantPermission( Guid permissionId )
        {
            if ( permissionId == Guid.Empty )
            {
                return Result.Failure( "Укажите идентификатор разрешения." );
            }

            if ( _permissions.Any( item => item.PermissionId == permissionId ) )
            {
                return Result.Success();
            }

            _permissions.Add( new RolePermission( Id, permissionId ) );
            return Result.Success();
        }

        public void RevokePermission( Guid permissionId )
        {
            _permissions.RemoveAll( item => item.PermissionId == permissionId );
        }
    }
}