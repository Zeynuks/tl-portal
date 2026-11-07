namespace Application.CQRSInterfaces
{
    public interface ICommandHandler<in TCommand>
    {
        Task<OperationResult> HandleAsync( TCommand command );
    }
}