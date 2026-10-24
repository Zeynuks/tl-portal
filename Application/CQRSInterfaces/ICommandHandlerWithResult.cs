namespace Application.CQRSInterfaces
{
    public interface ICommandHandlerWithResult<in TCommand, TResult>
    {
        Task<OperationResult<TResult>> HandleAsync( TCommand command );
    }

    public enum OperationError
    {
        Invalid,
        Unauthorized,
        Forbidden,
        NotFound,
        Conflict,
        RateLimited,
        Unavailable
    }

    public sealed record OperationResult<T>( T? Value, OperationError? Error )
    {
        public static OperationResult<T> Success( T value )
        {
            return new OperationResult<T>( value, null );
        }

        public static OperationResult<T> Failure( OperationError error )
        {
            return new OperationResult<T>( default, error );
        }
    }

    public sealed class IdentityWriteConflictException : Exception
    {
    }

    public sealed class InvitationDeliveryException : Exception
    {
    }
}