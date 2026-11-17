using Application.CQRSInterfaces;

namespace Application.UseCases.Chats.Queries.ListChatMessages
{
    internal sealed class ListChatMessagesQueryHandler(
        IChatReadRepository chatReadRepository
    ) : IQueryHandlerWithResult<ListChatMessagesQuery, IReadOnlyList<ChatMessageResult>>
    {
        public async Task<OperationResult<IReadOnlyList<ChatMessageResult>>> HandleAsync( ListChatMessagesQuery query )
        {
            if ( query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<ChatMessageResult>>.Failure( OperationError.Invalid );
            }

            if ( !await chatReadRepository.IsParticipantAsync( query.ApplicationId, query.ActorId ) )
            {
                return OperationResult<IReadOnlyList<ChatMessageResult>>.Failure( OperationError.NotFound );
            }

            if ( query.BeforeMessageId is { } id &&
                 !await chatReadRepository.ContainsMessageAsync( query.ApplicationId, id ) )
            {
                return OperationResult<IReadOnlyList<ChatMessageResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<ChatMessageResult> page = await chatReadRepository.ListMessagesAsync(
                query.ApplicationId,
                query.ActorId,
                query.BeforeMessageId,
                query.Limit
            );

            return OperationResult<IReadOnlyList<ChatMessageResult>>.Success( page );
        }
    }
}