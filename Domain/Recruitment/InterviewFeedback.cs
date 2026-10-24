namespace Domain.Recruitment
{
    public sealed class InterviewFeedback
    {
        public Guid InterviewId { get; private set; }
        public int Score { get; private set; }
        public InterviewRecommendation Recommendation { get; private set; }
        public string Comment { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        internal InterviewFeedback(
            Guid interviewId,
            int score,
            InterviewRecommendation recommendation,
            string comment,
            DateTime createdAt
        )
        {
            ArgumentOutOfRangeException.ThrowIfLessThan( score, 1 );
            ArgumentOutOfRangeException.ThrowIfGreaterThan( score, 5 );
            InterviewId = interviewId;
            Score = score;
            Recommendation = recommendation;
            Comment = comment;
            CreatedAt = createdAt;
        }
    }
}