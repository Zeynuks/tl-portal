using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.UseCases.Identity;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;

namespace PortalApi.Security
{
    internal sealed record PermissionRequirement( PermissionName Code ) : IAuthorizationRequirement;

    internal sealed class PermissionHandler( IPermissionRepository permissionRepository )
        : AuthorizationHandler<PermissionRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement
        )
        {
            if ( Guid.TryParse( context.User.FindFirstValue( JwtRegisteredClaimNames.Sub ), out Guid accountId ) &&
                 await permissionRepository.HasPermissionAsync( accountId, requirement.Code ) )
            {
                context.Succeed( requirement );
            }
        }
    }
}