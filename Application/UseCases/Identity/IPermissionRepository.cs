using Domain.Identity;

namespace Application.UseCases.Identity
{
    public interface IPermissionRepository
    {
        Task<bool> HasPermissionAsync( Guid accountId, PermissionName permission );
        Task<Permission[]> ListAsync();
        Task<Permission?> GetByCodeAsync( PermissionName code );
    }
}