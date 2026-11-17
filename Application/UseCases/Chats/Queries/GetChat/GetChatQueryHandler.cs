using Application.CQRSInterfaces;

namespace Application.UseCases.Chats.Queries.GetChat
{
    internal sealed class GetChatQueryHandler(
        IChatReadRepository chatReadRepository
    ) : IQueryHandlerWithResult<GetChatQuery, ChatSummaryResult>
    {
        public async Task<OperationResult<ChatSummaryResult>> HandleAsync( GetChatQuery query )
        {
            ChatSummaryResult? summary = await chatReadRepository.GetSummaryAsync( query.ApplicationId, query.ActorId );

            return summary is null
                ? OperationResult<ChatSummaryResult>.Failure( OperationError.NotFound )
                : OperationResult<ChatSummaryResult>.Success( summary );
        }
    }
}