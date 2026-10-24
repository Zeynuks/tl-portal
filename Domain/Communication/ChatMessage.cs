using Domain.Common;

namespace Domain.Communication
{
    public sealed class ChatMessage : Entity<Guid>
    {
        public Guid ApplicationId { get; private set; }
        public Guid AuthorAccountId { get; private set; }
        public string? Body { get; private set; }
        public DateTime SentAt { get; private set; }

        private ChatMessage(
            Guid id,
            Guid applicationId,
            Guid authorAccountId,
            string? body,
            DateTime sentAt
        )
        {
            Id = id;
            ApplicationId = applicationId;
            AuthorAccountId = authorAccountId;
            Body = body;
            SentAt = sentAt;
        }

        private readonly List<MessageAttachment> _attachments = [ ];

        public IReadOnlyCollection<MessageAttachment> Attachments => _attachments.AsReadOnly();

        internal static ChatMessage Create(
            Guid applicationId,
            Guid authorAccountId,
            string? body,
            DateTime sentAt,
            IEnumerable<Guid> fileIds )
        {
            ChatMessage message = new( Guid.NewGuid(), applicationId, authorAccountId, body, sentAt );
            message._attachments.AddRange( fileIds.Select( fileId => new MessageAttachment( message.Id, fileId ) ) );
            return message;
        }
    }
}