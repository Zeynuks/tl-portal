using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Files;
using Application.UseCases.Identity;
using Domain.Files;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Commands.UploadCandidateDocument
{
    internal sealed class UploadCandidateDocumentCommandHandler(
        ICandidateDocumentRepository candidateDocumentRepository,
        IUserRepository userRepository,
        IFileObjectStorage storage,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<UploadCandidateDocumentCommand, CandidateDocumentResult>
    {
        public async Task<OperationResult<CandidateDocumentResult>> HandleAsync(
            UploadCandidateDocumentCommand command )
        {
            bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
            Guid? candidateId = await candidateDocumentRepository.GetAccessibleCandidateIdAsync(
                command.CandidateId,
                command.ActorId,
                isAdmin,
                canWrite: true
            );
            if ( candidateId is null )
            {
                return OperationResult<CandidateDocumentResult>.Failure( OperationError.NotFound );
            }

            FileUploadMetadata? metadata = await command.Upload.ReadMetadataAsync( command.CancellationToken );
            if ( metadata is null )
            {
                return OperationResult<CandidateDocumentResult>.Failure( OperationError.Invalid );
            }

            string? label = string.IsNullOrWhiteSpace( command.Label ) ? null : command.Label.Trim();
            string key = $"documents/{Guid.NewGuid():N}";
            await storage.UploadAsync( key, command.Upload.Content, metadata.ContentType, command.CancellationToken );

            OperationResult<CandidateDocumentResult> result;
            try
            {
                result = await unitOfWork.InTransactionAsync( async () =>
                {
                    bool currentlyAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                    Guid? accessibleId = await candidateDocumentRepository.GetAccessibleCandidateIdAsync(
                        command.CandidateId,
                        command.ActorId,
                        currentlyAdmin,
                        canWrite: true
                    );
                    if ( accessibleId != candidateId )
                    {
                        return OperationResult<CandidateDocumentResult>.Failure( OperationError.NotFound );
                    }

                    StoredFile file = StoredFile.Register(
                        key,
                        metadata.Name,
                        metadata.ContentType,
                        command.Upload.Length,
                        command.ActorId,
                        clock.GetUtcNow().UtcDateTime
                    );
                    CandidateDocument document = new( candidateId.Value, file.Id, label );
                    candidateDocumentRepository.Add( file, document );
                    await unitOfWork.CommitAsync();

                    return OperationResult<CandidateDocumentResult>.Success(
                        CandidateDocumentResult.From( file, label )
                    );
                } );
            }
            catch ( WriteConflictException )
            {
                await storage.DeleteAsync( key, CancellationToken.None );
                throw;
            }

            if ( result.Error is not null )
            {
                await storage.DeleteAsync( key, CancellationToken.None );
            }

            return result;
        }
    }
}