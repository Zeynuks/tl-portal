using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class ApplicationStageEvent : Entity<Guid>
    {
        public Guid ApplicationId { get; private set; }
        public Guid? FromStageId { get; private set; }
        public Guid ToStageId { get; private set; }
        public int SequenceNumber { get; private set; }
        public Guid ChangedByAccountId { get; private set; }
        public DateTime ChangedAt { get; private set; }

        internal static ApplicationStageEvent Create(
            Guid applicationId,
            Guid? fromStageId,
            Guid toStageId,
            int sequenceNumber,
            Guid changedByAccountId,
            DateTime changedAt
        )
        {
            return new ApplicationStageEvent(
                Guid.NewGuid(),
                applicationId,
                fromStageId,
                toStageId,
                sequenceNumber,
                changedByAccountId,
                changedAt
            );
        }

        private ApplicationStageEvent(
            Guid id,
            Guid applicationId,
            Guid? fromStageId,
            Guid toStageId,
            int sequenceNumber,
            Guid changedByAccountId,
            DateTime changedAt
        )
        {
            Id = id;
            ApplicationId = applicationId;
            FromStageId = fromStageId;
            ToStageId = toStageId;
            SequenceNumber = sequenceNumber;
            ChangedByAccountId = changedByAccountId;
            ChangedAt = changedAt;
        }
    }
}