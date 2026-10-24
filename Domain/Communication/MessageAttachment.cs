namespace Domain.Communication
{
    public sealed class MessageAttachment
    {
        public Guid MessageId { get; private set; }
        public Guid FileId { get; private set; }

        internal MessageAttachment(
            Guid messageId,
            Guid fileId
        )
        {
            MessageId = messageId;
            FileId = fileId;
        }
    }
}