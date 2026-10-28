namespace Application.UseCases.Identity
{
    public interface IPermissionRepository
    {
        Task<bool> HasPermissionAsync( Guid accountId, string permission );
    }
}