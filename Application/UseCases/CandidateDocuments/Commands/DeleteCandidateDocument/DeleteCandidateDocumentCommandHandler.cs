using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Files;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Commands.DeleteCandidateDocument
{
    internal sealed class DeleteCandidateDocumentCommandHandler(
        ICandidateDocumentRepository documents,
        IUserRepository users,
        IFileObjectStorage storage,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandler<DeleteCandidateDocumentCommand>
    {
        public async Task<OperationResult> HandleAsync( DeleteCandidateDocumentCommand command )
        {
            OperationResult<string> archived = await unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Guid? candidateId = await documents.GetAccessibleCandidateIdAsync(
                    command.CandidateId,
                    command.ActorId,
                    isAdmin,
                    canWrite: true
                );
                if ( candidateId is not { } id )
                {
                    return OperationResult<string>.Failure( OperationError.NotFound );
                }

                StoredFile? file = await documents.GetFileAsync( id, command.FileId, includeArchived: true );
                if ( file is null )
                {
                    return OperationResult<string>.Failure( OperationError.NotFound );
                }

                if ( !isAdmin && file.UploadedByAccountId != command.ActorId )
                {
                    return OperationResult<string>.Failure( OperationError.Forbidden );
                }

                if ( await documents.HasOtherReferencesAsync( id, file.Id ) )
                {
                    return OperationResult<string>.Failure( OperationError.Conflict );
                }

                file.Archive( clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<string>.Success( file.StorageKey );
            } );

            if ( archived.Error is { } error )
            {
                return OperationResult.Failure( error );
            }

            await storage.DeleteAsync( archived.Value!, command.CancellationToken );

            return OperationResult.Success;
        }
    }
}