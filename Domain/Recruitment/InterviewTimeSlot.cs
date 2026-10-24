namespace Domain.Recruitment
{
    public sealed record InterviewTimeSlot
    {
        public DateTime StartsAt { get; }
        public DateTime EndsAt { get; }

        public InterviewTimeSlot( DateTime startsAt, DateTime endsAt )
        {
            if ( endsAt <= startsAt )
            {
                throw new ArgumentException( "Интервью должно закончиться после начала." );
            }

            StartsAt = startsAt;
            EndsAt = endsAt;
        }
    }
}