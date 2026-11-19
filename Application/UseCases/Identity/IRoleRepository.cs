using Domain.Identity;

namespace Application.UseCases.Identity
{
    public interface IRoleRepository
    {
        Task<Guid> GetRoleIdAsync( RoleName role );
        Task<IReadOnlyDictionary<RoleName, Guid>> GetRolesAsync();
        Task<Role[]> ListWithPermissionsAsync();
        Task<Role?> GetWithPermissionsAsync( RoleName code );
    }
}