using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateDocuments.Queries.ListCandidateDocuments
{
    internal sealed class ListCandidateDocumentsQueryHandler(
        ICandidateDocumentRepository documents,
        IUserRepository users
    ) : IQueryHandlerWithResult<ListCandidateDocumentsQuery, IReadOnlyList<CandidateDocumentResult>>
    {
        public async Task<OperationResult<IReadOnlyList<CandidateDocumentResult>>> HandleAsync(
            ListCandidateDocumentsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<CandidateDocumentResult>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            Guid? candidateId = await documents.GetAccessibleCandidateIdAsync(
                query.CandidateId,
                query.ActorId,
                isAdmin,
                canWrite: false
            );
            if ( candidateId is not { } id )
            {
                return OperationResult<IReadOnlyList<CandidateDocumentResult>>.Failure( OperationError.NotFound );
            }

            IReadOnlyList<CandidateDocumentResult> files = await documents.ListAsync( id, query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<CandidateDocumentResult>>.Success( files );
        }
    }
}