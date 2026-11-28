using Contracts.Outbox;
using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Files;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Commands.DeleteCandidateDocument
{
    internal sealed class DeleteCandidateDocumentCommandHandler(
        ICandidateDocumentRepository candidateDocumentRepository,
        IUserRepository userRepository,
        IOutbox outbox,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandler<DeleteCandidateDocumentCommand>
    {
        public Task<OperationResult> HandleAsync( DeleteCandidateDocumentCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Guid? candidateId = await candidateDocumentRepository.GetAccessibleCandidateIdAsync(
                    command.CandidateId,
                    command.ActorId,
                    isAdmin,
                    canWrite: true
                );
                if ( candidateId is not { } id )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                StoredFile? file =
                    await candidateDocumentRepository.GetFileAsync( id, command.FileId, includeArchived: true );
                if ( file is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( !isAdmin && file.UploadedByAccountId != command.ActorId )
                {
                    return OperationResult.Failure( OperationError.Forbidden );
                }

                if ( await candidateDocumentRepository.HasOtherReferencesAsync( id, file.Id ) )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                if ( file.DeletedAt is not null )
                {
                    return OperationResult.Success;
                }

                file.Archive( clock.GetUtcNow().UtcDateTime );
                outbox.Enqueue( $"delete:{file.Id}", new DeleteStoredObjectV1( file.StorageKey ) );
                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}