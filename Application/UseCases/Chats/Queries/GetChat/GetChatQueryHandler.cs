using Application.CQRSInterfaces;

namespace Application.UseCases.Chats.Queries.GetChat
{
    internal sealed class GetChatQueryHandler( IChatReadRepository chats ) : IQueryHandlerWithResult<GetChatQuery, ChatSummaryResult>
    {
        public async Task<OperationResult<ChatSummaryResult>> HandleAsync( GetChatQuery query )
        {
            ChatSummaryResult? summary = await chats.GetSummaryAsync( query.ApplicationId, query.ActorId );

            return summary is null
                ? OperationResult<ChatSummaryResult>.Failure( OperationError.NotFound )
                : OperationResult<ChatSummaryResult>.Success( summary );
        }
    }
}