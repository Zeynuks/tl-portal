namespace Domain.Identity
{
    public sealed class RolePermission
    {
        public Guid RoleId { get; private set; }
        public Guid PermissionId { get; private set; }

        internal RolePermission(
            Guid roleId,
            Guid permissionId
        )
        {
            RoleId = roleId;
            PermissionId = permissionId;
        }
    }
}