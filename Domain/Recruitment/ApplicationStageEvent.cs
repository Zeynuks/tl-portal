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
        public string? Feedback { get; private set; }

        internal Result AddFeedback( Guid actorId, string feedback )
        {
            if ( FromStageId is null || ChangedByAccountId != actorId || Feedback is not null
                 || string.IsNullOrWhiteSpace( feedback ) )
            {
                return Result.Failure( "Добавить комментарий к этому переходу нельзя." );
            }

            Feedback = feedback.Trim();

            return Result.Success();
        }

        internal static ApplicationStageEvent Create(
            Guid applicationId,
            Guid? fromStageId,
            Guid toStageId,
            int sequenceNumber,
            Guid changedByAccountId,
            DateTime changedAt,
            string? feedback
        )
        {
            return new ApplicationStageEvent(
                Guid.NewGuid(),
                applicationId,
                fromStageId,
                toStageId,
                sequenceNumber,
                changedByAccountId,
                changedAt,
                feedback
            );
        }

        private ApplicationStageEvent(
            Guid id,
            Guid applicationId,
            Guid? fromStageId,
            Guid toStageId,
            int sequenceNumber,
            Guid changedByAccountId,
            DateTime changedAt,
            string? feedback
        )
        {
            Id = id;
            ApplicationId = applicationId;
            FromStageId = fromStageId;
            ToStageId = toStageId;
            SequenceNumber = sequenceNumber;
            ChangedByAccountId = changedByAccountId;
            ChangedAt = changedAt;
            Feedback = feedback;
        }
    }
}