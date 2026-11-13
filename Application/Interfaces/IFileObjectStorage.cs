namespace Application.Interfaces
{
    public interface IFileObjectStorage
    {
        Task UploadAsync( string key, Stream content, string contentType, CancellationToken cancellationToken );
        Task<StoredFileContent?> OpenAsync( string key, CancellationToken cancellationToken );
        Task DeleteAsync( string key, CancellationToken cancellationToken );
    }

    public sealed class StoredFileContent( Stream stream, IDisposable owner ) : IDisposable
    {
        public Stream Stream { get; } = stream;

        public void Dispose()
        {
            owner.Dispose();
        }
    }

    public sealed class FileStorageException( Exception innerException )
        : Exception( "File storage operation failed.", innerException );
}