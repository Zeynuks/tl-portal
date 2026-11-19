using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class ApplicationNote : Entity<Guid>
    {
        public Guid ApplicationId { get; private set; }
        public Guid AuthorAccountId { get; private set; }
        public string Body { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public static Result<ApplicationNote> Write(
            Guid applicationId,
            Guid authorAccountId,
            string body,
            DateTime createdAt
        )
        {
            if ( string.IsNullOrWhiteSpace( body ) )
            {
                return Result<ApplicationNote>.Failure( "Note body is required." );
            }

            return Result<ApplicationNote>.Success(
                new ApplicationNote( Guid.NewGuid(), applicationId, authorAccountId, body.Trim(), createdAt )
            );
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