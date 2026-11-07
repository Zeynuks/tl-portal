namespace Application.CQRSInterfaces
{
    public sealed class OperationResult
    {
        public static OperationResult Success { get; } = new( null );

        public OperationError? Error { get; }

        private OperationResult( OperationError? error )
        {
            Error = error;
        }

        public static OperationResult Failure( OperationError error )
        {
            return new OperationResult( error );
        }
    }
}