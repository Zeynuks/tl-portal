namespace Domain.Identity
{
    public sealed class AccountRole
    {
        public Guid AccountId { get; private set; }
        public Guid RoleId { get; private set; }

        internal AccountRole(
            Guid accountId,
            Guid roleId
        )
        {
            AccountId = accountId;
            RoleId = roleId;
        }
    }
}