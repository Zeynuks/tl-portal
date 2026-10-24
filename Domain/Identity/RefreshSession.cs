using Domain.Common;

namespace Domain.Identity
{
    public sealed class RefreshSession : Entity<Guid>
    {
        public Guid AccountId { get; private set; }
        public string TokenHash { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid? ReplacedById { get; private set; }

        public static RefreshSession Start(
            Guid accountId,
            string tokenHash,
            DateTime expiresAt,
            DateTime createdAt
        )
        {
            return new RefreshSession( Guid.NewGuid(), accountId, tokenHash, expiresAt, createdAt );
        }

        private RefreshSession(
            Guid id,
            Guid accountId,
            string tokenHash,
            DateTime expiresAt,
            DateTime createdAt
        )
        {
            Id = id;
            AccountId = accountId;
            TokenHash = tokenHash;
            ExpiresAt = expiresAt;
            CreatedAt = createdAt;
        }

        public bool IsActive( DateTime now )
        {
            return RevokedAt is null && now < ExpiresAt;
        }

        public void Revoke( DateTime now )
        {
            RevokedAt ??= now;
        }

        public bool ReplaceWith( RefreshSession replacement, DateTime now )
        {
            if ( !IsActive( now ) || replacement.AccountId != AccountId || replacement.Id == Id ||
                 !replacement.IsActive( now ) )
            {
                return false;
            }

            Revoke( now );
            ReplacedById = replacement.Id;
            return true;
        }
    }
}