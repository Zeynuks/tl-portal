using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Files;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Files
{
    public sealed class AvatarService(
        IAvatarRepository avatarRepository,
        IFileObjectStorage storage,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        ILogger<AvatarService> logger
    )
    {
        public const long MaxBytes = 5 * 1024 * 1024;

        public async Task<OperationResult<FileDownload>> DownloadAsync( Guid accountId,
            CancellationToken cancellationToken )
        {
            AvatarProfiles profiles = await avatarRepository.GetActiveProfilesAsync( accountId );
            Guid? fileId = profiles.Candidate?.AvatarFileId ?? profiles.Employee?.AvatarFileId;
            if ( fileId is not { } id || await avatarRepository.GetFileAsync( id ) is not { } file )
            {
                return OperationResult<FileDownload>.Failure( OperationError.NotFound );
            }

            StoredFileContent? content = await storage.OpenAsync( file.StorageKey, cancellationToken );

            return content is null
                ? OperationResult<FileDownload>.Failure( OperationError.NotFound )
                : OperationResult<FileDownload>.Success( new FileDownload( file.OriginalName, file.MimeType,
                    content ) );
        }

        public async Task<OperationResult<Guid>> UploadAsync(
            Guid accountId,
            FileUpload upload,
            CancellationToken cancellationToken
        )
        {
            if ( upload.Length > MaxBytes ||
                 await upload.ReadMetadataAsync( cancellationToken ) is not
                     { ContentType: FileUpload.Png or FileUpload.Jpeg } metadata )
            {
                return OperationResult<Guid>.Failure( OperationError.Invalid );
            }

            string storageKey = $"avatars/{Guid.NewGuid():N}";
            await storage.UploadAsync( storageKey, upload.Content, metadata.ContentType, cancellationToken );

            StoredFile file = StoredFile.Register(
                storageKey,
                metadata.Name,
                metadata.ContentType,
                upload.Length,
                accountId,
                clock.GetUtcNow().UtcDateTime
            );
            OperationResult result;
            try
            {
                result = await SetAvatarAsync( accountId, file );
            }
            catch ( WriteConflictException )
            {
                await DeleteObjectAsync( storageKey );
                throw;
            }

            if ( result.Error is { } error )
            {
                await DeleteObjectAsync( storageKey );
                return OperationResult<Guid>.Failure( error );
            }

            return OperationResult<Guid>.Success( file.Id );
        }

        public Task<OperationResult> RemoveAsync( Guid accountId )
        {
            return SetAvatarAsync( accountId, null );
        }

        private async Task<OperationResult> SetAvatarAsync( Guid accountId, StoredFile? file )
        {
            OperationResult<StoredFile[]> result = await unitOfWork.InTransactionAsync( async () =>
            {
                AvatarProfiles profiles = await avatarRepository.GetActiveProfilesAsync( accountId );
                if ( !profiles.Exists )
                {
                    return OperationResult<StoredFile[]>.Failure( OperationError.NotFound );
                }

                Guid?[] previousIds = [ profiles.Candidate?.AvatarFileId, profiles.Employee?.AvatarFileId ];
                Guid[] replacedIds = previousIds.OfType<Guid>().Distinct().ToArray();

                if ( file is not null )
                {
                    avatarRepository.Add( file );
                }

                profiles.Candidate?.SetAvatar( file?.Id );
                profiles.Employee?.SetAvatar( file?.Id );
                await unitOfWork.CommitAsync();

                if ( replacedIds.Length == 0 )
                {
                    return OperationResult<StoredFile[]>.Success( [ ] );
                }

                StoredFile[] retired = await avatarRepository.FindUnreferencedAvatarsAsync( accountId, replacedIds );
                DateTime now = clock.GetUtcNow().UtcDateTime;
                foreach ( StoredFile avatar in retired )
                {
                    avatar.Archive( now );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<StoredFile[]>.Success( retired );
            } );

            if ( result.Error is { } error )
            {
                return OperationResult.Failure( error );
            }

            foreach ( StoredFile retired in result.Value! )
            {
                await DeleteObjectAsync( retired.StorageKey );
            }

            return OperationResult.Success;
        }

        private async Task DeleteObjectAsync( string storageKey )
        {
            try
            {
                await storage.DeleteAsync( storageKey, CancellationToken.None );
            }
            catch ( FileStorageException exception )
            {
                logger.LogWarning( exception, "Could not remove avatar object {StorageKey}.", storageKey );
            }
        }
    }
}