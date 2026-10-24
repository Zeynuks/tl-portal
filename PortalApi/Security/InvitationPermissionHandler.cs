using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Interfaces;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;

namespace PortalApi.Security
{
    internal sealed class InvitationPermissionRequirement : IAuthorizationRequirement
    {
    }

    internal sealed class InvitationPermissionHandler( IIdentityStore store )
        : AuthorizationHandler<InvitationPermissionRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            InvitationPermissionRequirement requirement
        )
        {
            if ( Guid.TryParse( context.User.FindFirstValue( JwtRegisteredClaimNames.Sub ), out Guid accountId ) &&
                 await store.HasPermissionAsync( accountId, Permission.ManageCandidateInvitations ) )
            {
                context.Succeed( requirement );
            }
        }
    }
}