using System.Net;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Application.Interfaces;

namespace Infrastructure.Storage
{
    internal sealed class S3FileObjectStorage(
        IAmazonS3 client,
        S3Options options
    ) : IFileObjectStorage, IDisposable
    {
        private readonly SemaphoreSlim _bucketLock = new( 1, 1 );
        private volatile bool _bucketReady;

        public async Task UploadAsync( string key, Stream content, string contentType,
            CancellationToken cancellationToken )
        {
            try
            {
                await EnsureBucketAsync( cancellationToken );
                PutObjectRequest request = new()
                {
                    BucketName = options.Bucket,
                    Key = key,
                    InputStream = content,
                    ContentType = contentType,
                    AutoCloseStream = false
                };
                await client.PutObjectAsync( request, cancellationToken );
            }
            catch ( AmazonServiceException exception )
            {
                throw new FileStorageException( exception );
            }
        }

        public async Task<StoredFileContent?> OpenAsync( string key, CancellationToken cancellationToken )
        {
            try
            {
                GetObjectResponse response = await client.GetObjectAsync( options.Bucket, key, cancellationToken );

                return new StoredFileContent( response.ResponseStream, response );
            }
            catch ( AmazonS3Exception exception ) when ( exception.StatusCode == HttpStatusCode.NotFound )
            {
                return null;
            }
            catch ( AmazonServiceException exception )
            {
                throw new FileStorageException( exception );
            }
        }

        public async Task DeleteAsync( string key, CancellationToken cancellationToken )
        {
            try
            {
                await client.DeleteObjectAsync( options.Bucket, key, cancellationToken );
            }
            catch ( AmazonS3Exception exception ) when ( exception.ErrorCode == "NoSuchKey" )
            {
            }
            catch ( AmazonServiceException exception )
            {
                throw new FileStorageException( exception );
            }
        }

        private async Task EnsureBucketAsync( CancellationToken cancellationToken )
        {
            if ( !options.CreateBucketIfMissing || _bucketReady )
            {
                return;
            }

            await _bucketLock.WaitAsync( cancellationToken );
            try
            {
                if ( _bucketReady )
                {
                    return;
                }

                try
                {
                    await client.PutBucketAsync( new PutBucketRequest
                    {
                        BucketName = options.Bucket
                    }, cancellationToken );
                }
                catch ( AmazonS3Exception exception ) when ( exception.ErrorCode == "BucketAlreadyOwnedByYou" )
                {
                }

                _bucketReady = true;
            }
            finally
            {
                _bucketLock.Release();
            }
        }

        public void Dispose()
        {
            _bucketLock.Dispose();
        }
    }
}