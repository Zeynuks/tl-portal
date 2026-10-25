using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace PortalApi.Security
{
    internal sealed record PermissionRequirement( string Code ) : IAuthorizationRequirement;

    internal sealed class PermissionHandler( IIdentityStore store )
        : AuthorizationHandler<PermissionRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement
        )
        {
            if ( Guid.TryParse( context.User.FindFirstValue( JwtRegisteredClaimNames.Sub ), out Guid accountId ) &&
                 await store.HasPermissionAsync( accountId, requirement.Code ) )
            {
                context.Succeed( requirement );
            }
        }
    }
}