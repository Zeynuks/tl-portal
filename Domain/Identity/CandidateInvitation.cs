using Domain.Common;

namespace Domain.Identity
{
    public sealed class CandidateInvitation : Entity<Guid>
    {
        private const int _maximumAttempts = 5;

        public Guid AccountId { get; private set; }
        public Guid IssuedByAccountId { get; private set; }
        public string TokenHash { get; private set; }
        public string CodeHash { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? AcceptedAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public int FailedAttempts { get; private set; } = 0;
        public DateTime CreatedAt { get; private set; }

        public static CandidateInvitation Issue(
            Guid accountId,
            Guid issuedByAccountId,
            string tokenHash,
            string codeHash,
            DateTime createdAt
        )
        {
            return new CandidateInvitation(
                Guid.NewGuid(),
                accountId,
                issuedByAccountId,
                tokenHash,
                codeHash,
                createdAt.AddHours( 24 ),
                createdAt
            );
        }

        private CandidateInvitation(
            Guid id,
            Guid accountId,
            Guid issuedByAccountId,
            string tokenHash,
            string codeHash,
            DateTime expiresAt,
            DateTime createdAt
        )
        {
            Id = id;
            AccountId = accountId;
            IssuedByAccountId = issuedByAccountId;
            TokenHash = tokenHash;
            CodeHash = codeHash;
            ExpiresAt = expiresAt;
            CreatedAt = createdAt;
        }

        public bool IsUsable( DateTime now )
        {
            return AcceptedAt is null && RevokedAt is null && now < ExpiresAt && FailedAttempts < _maximumAttempts;
        }

        public void RecordFailedAttempt( DateTime now )
        {
            if ( IsUsable( now ) )
            {
                FailedAttempts++;
            }
        }

        public bool AllowsResend( DateTime now )
        {
            return now >= ResendAvailableAt;
        }

        public bool Accept( DateTime now )
        {
            if ( !IsUsable( now ) )
            {
                return false;
            }

            AcceptedAt = now;

            return true;
        }

        public void Revoke( DateTime now )
        {
            RevokedAt ??= now;
        }

        public DateTime ResendAvailableAt => CreatedAt.AddSeconds( 60 );

        public CandidateInvitationStatus GetStatus( DateTime now )
        {
            if ( AcceptedAt is not null )
            {
                return CandidateInvitationStatus.Accepted;
            }

            if ( RevokedAt is not null )
            {
                return CandidateInvitationStatus.Revoked;
            }

            if ( now >= ExpiresAt )
            {
                return CandidateInvitationStatus.Expired;
            }

            return FailedAttempts >= _maximumAttempts
                ? CandidateInvitationStatus.Locked
                : CandidateInvitationStatus.Pending;
        }
    }
}