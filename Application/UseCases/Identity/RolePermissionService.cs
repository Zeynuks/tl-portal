using Application.CQRSInterfaces;
using Domain.Identity;

namespace Application.UseCases.Identity
{
    public sealed class RolePermissionService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository,
        IUnitOfWork unitOfWork
    )
    {
        public async Task<OperationResult<RolePermissionCatalog>> GetCatalogAsync( Guid actorId )
        {
            if ( !await userRepository.HasRoleAsync( actorId, RoleName.Admin ) )
            {
                return OperationResult<RolePermissionCatalog>.Failure( OperationError.Forbidden );
            }

            Role[] roles = await roleRepository.ListWithPermissionsAsync();
            Permission[] permissions = await permissionRepository.ListAsync();

            return OperationResult<RolePermissionCatalog>.Success( new RolePermissionCatalog( roles, permissions ) );
        }

        public Task<OperationResult> SetGrantAsync( Guid actorId, string roleCode, string permissionCode, bool granted )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( !await userRepository.HasRoleAsync( actorId, RoleName.Admin ) )
                {
                    return OperationResult.Failure( OperationError.Forbidden );
                }

                if ( !Enum.TryParse( roleCode, ignoreCase: true, out RoleName roleName ) ||
                     !string.Equals( roleName.ToString(), roleCode, StringComparison.OrdinalIgnoreCase ) ||
                     !Enum.IsDefined( roleName ) ||
                     !Enum.TryParse( permissionCode, ignoreCase: true, out PermissionName permissionName ) ||
                     !string.Equals( permissionName.ToString(), permissionCode, StringComparison.OrdinalIgnoreCase ) ||
                     !Enum.IsDefined( permissionName ) )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                Role? role = await roleRepository.GetWithPermissionsAsync( roleName );
                Permission? permission = await permissionRepository.GetByCodeAsync( permissionName );
                if ( role is null || permission is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( granted )
                {
                    if ( !RolePermissionPolicy.CanGrant( role.Code, permission.Code ) ||
                         role.GrantPermission( permission.Id ).IsFailure )
                    {
                        return OperationResult.Failure( OperationError.Conflict );
                    }
                }
                else
                {
                    role.RevokePermission( permission.Id );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }

    public sealed record RolePermissionCatalog( IReadOnlyList<Role> Roles, IReadOnlyList<Permission> Permissions );
}