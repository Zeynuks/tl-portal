namespace Infrastructure.Outbox
{
    internal sealed class InboxReceipt
    {
        public string Consumer { get; init; } = null!;
        public Guid MessageId { get; init; }
        public Guid LeaseId { get; init; }
        public DateTime LeaseUntil { get; init; }
        public DateTime? CompletedAt { get; init; }
    }
}