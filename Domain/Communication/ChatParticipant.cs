namespace Domain.Communication
{
    public sealed class ChatParticipant
    {
        public Guid ApplicationId { get; private set; }
        public Guid AccountId { get; private set; }
        public DateTime JoinedAt { get; private set; }
        public DateTime? LeftAt { get; private set; }
        public DateTime? LastReadAt { get; private set; }

        internal void MarkRead( DateTime sentAt )
        {
            if ( LastReadAt is null || LastReadAt < sentAt )
            {
                LastReadAt = sentAt;
            }
        }

        internal ChatParticipant(
            Guid applicationId,
            Guid accountId,
            DateTime joinedAt
        )
        {
            ApplicationId = applicationId;
            AccountId = accountId;
            JoinedAt = joinedAt;
        }
    }
}