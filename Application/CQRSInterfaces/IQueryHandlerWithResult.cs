namespace Application.CQRSInterfaces
{
    public interface IQueryHandlerWithResult<in TQuery, TResult>
    {
        Task<OperationResult<TResult>> HandleAsync( TQuery query );
    }
}