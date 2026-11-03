using Domain.Common;

namespace Domain.Identity
{
    public sealed class Permission : Entity<Guid>
    {
        public PermissionName Code { get; private set; }
        public string? Description { get; private set; }

        public static Permission Create(
            PermissionName code,
            string? description
        )
        {
            if ( !Enum.IsDefined( code ) )
            {
                throw new ArgumentOutOfRangeException( nameof( code ) );
            }

            return new Permission( Guid.NewGuid(), code, description );
        }

        private Permission(
            Guid id,
            PermissionName code,
            string? description
        )
        {
            Id = id;
            Code = code;
            Description = description;
        }
    }
}