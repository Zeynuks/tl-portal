using Domain.Common;

namespace Domain.Files
{
    public sealed class StoredFile : Entity<Guid>, ISoftDeletable
    {
        public const int MaxOriginalNameLength = 255;

        public string StorageKey { get; private set; }
        public string OriginalName { get; private set; }
        public string MimeType { get; private set; }
        public long SizeBytes { get; private set; }
        public Guid UploadedByAccountId { get; private set; }
        public DateTime UploadedAt { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        public void Archive( DateTime now )
        {
            DeletedAt ??= now;
        }

        public static StoredFile Register(
            string storageKey,
            string originalName,
            string mimeType,
            long sizeBytes,
            Guid uploadedByAccountId,
            DateTime uploadedAt
        )
        {
            return new StoredFile(
                Guid.NewGuid(),
                storageKey,
                originalName,
                mimeType,
                sizeBytes,
                uploadedByAccountId,
                uploadedAt
            );
        }

        private StoredFile(
            Guid id,
            string storageKey,
            string originalName,
            string mimeType,
            long sizeBytes,
            Guid uploadedByAccountId,
            DateTime uploadedAt
        )
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero( sizeBytes );
            Id = id;
            StorageKey = storageKey;
            OriginalName = originalName;
            MimeType = mimeType;
            SizeBytes = sizeBytes;
            UploadedByAccountId = uploadedByAccountId;
            UploadedAt = uploadedAt;
        }
    }
}