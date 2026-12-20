using Application.CQRSInterfaces;

namespace Application.UseCases.Identity.Queries.GetCurrentAccount
{
    internal sealed class GetCurrentAccountQueryHandler(
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<GetCurrentAccountQuery, CurrentAccountResult>
    {
        public async Task<OperationResult<CurrentAccountResult>> HandleAsync( GetCurrentAccountQuery query )
        {
            CurrentAccountResult? result = await userRepository.GetCurrentAccountAsync( query.AccountId );

            return result is null
                ? OperationResult<CurrentAccountResult>.Failure( OperationError.NotFound )
                : OperationResult<CurrentAccountResult>.Success( result );
        }
    }
}