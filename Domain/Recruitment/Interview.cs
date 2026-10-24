using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class Interview : AggregateRoot<Guid>
    {
        public Guid ApplicationId { get; private set; }
        public Guid InterviewerEmployeeId { get; private set; }
        public InterviewType Type { get; private set; }
        public InterviewTimeSlot TimeSlot { get; private set; }
        private DateTime StartsAt => TimeSlot.StartsAt;
        private DateTime EndsAt => TimeSlot.EndsAt;
        public InterviewStatus Status { get; private set; } = InterviewStatus.Scheduled;

        public static Interview Schedule(
            Guid applicationId,
            Guid interviewerEmployeeId,
            InterviewType type,
            InterviewTimeSlot timeSlot
        )
        {
            return new Interview(
                Guid.NewGuid(),
                applicationId,
                interviewerEmployeeId,
                type,
                timeSlot.StartsAt,
                timeSlot.EndsAt
            );
        }

        private Interview(
            Guid id,
            Guid applicationId,
            Guid interviewerEmployeeId,
            InterviewType type,
            DateTime startsAt,
            DateTime endsAt
        )
        {
            Id = id;
            ApplicationId = applicationId;
            InterviewerEmployeeId = interviewerEmployeeId;
            Type = type;
            TimeSlot = new InterviewTimeSlot( startsAt, endsAt );
        }

        public InterviewFeedback? Feedback { get; private set; }

        public Result Reschedule( InterviewTimeSlot timeSlot )
        {
            if ( Status != InterviewStatus.Scheduled )
            {
                return Result.Failure( "Перенести можно только запланированное интервью." );
            }

            TimeSlot = timeSlot ?? throw new ArgumentNullException( nameof( timeSlot ) );

            return Result.Success();
        }

        public Result Complete( int score, InterviewRecommendation recommendation, string comment, DateTime now )
        {
            if ( Status != InterviewStatus.Scheduled || score is < 1 or > 5 || !Enum.IsDefined( recommendation ) )
            {
                return Result.Failure( "Интервью нельзя завершить с указанной оценкой." );
            }

            Feedback = new InterviewFeedback( Id, score, recommendation, comment, now );
            Status = InterviewStatus.Completed;

            return Result.Success();
        }

        public Result Cancel()
        {
            if ( Status != InterviewStatus.Scheduled )
            {
                return Result.Failure( "Отменить можно только запланированное интервью." );
            }

            Status = InterviewStatus.Cancelled;

            return Result.Success();
        }
    }
}