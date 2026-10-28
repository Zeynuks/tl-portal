namespace Application
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
        Task<T> InTransactionAsync<T>( Func<Task<T>> action );
    }
}