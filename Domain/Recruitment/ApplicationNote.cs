using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class ApplicationNote : Entity<Guid>
    {
        public Guid ApplicationId { get; private set; }
        public Guid AuthorAccountId { get; private set; }
        public string Body { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public static ApplicationNote Write(
            Guid applicationId,
            Guid authorAccountId,
            string body,
            DateTime createdAt
        )
        {
            return new ApplicationNote( Guid.NewGuid(), applicationId, authorAccountId, body, createdAt );
        }

        private ApplicationNote(
            Guid id,
            Guid applicationId,
            Guid authorAccountId,
            string body,
            DateTime createdAt
        )
        {
            Id = id;
            ApplicationId = applicationId;
            AuthorAccountId = authorAccountId;
            Body = body;
            CreatedAt = createdAt;
        }
    }
}