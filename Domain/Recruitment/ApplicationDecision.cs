namespace Domain.Recruitment
{
    public sealed class ApplicationDecision
    {
        public Guid ApplicationId { get; private set; }
        public ApplicationOutcome Outcome { get; private set; }
        public Guid? RejectionReasonId { get; private set; }
        public Guid DecidedByAccountId { get; private set; }
        public DateTime DecidedAt { get; private set; }

        internal ApplicationDecision(
            Guid applicationId,
            ApplicationOutcome outcome,
            Guid? rejectionReasonId,
            Guid decidedByAccountId,
            DateTime decidedAt
        )
        {
            if ( !Enum.IsDefined( outcome ) || outcome == ApplicationOutcome.Rejected != rejectionReasonId.HasValue )
            {
                throw new ArgumentException( "Причина отказа обязательна только при отказе." );
            }

            ApplicationId = applicationId;
            Outcome = outcome;
            RejectionReasonId = rejectionReasonId;
            DecidedByAccountId = decidedByAccountId;
            DecidedAt = decidedAt;
        }
    }
}