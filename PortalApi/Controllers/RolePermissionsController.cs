using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Contracts.IdentityDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/roles" )]
    [Authorize]
    public sealed class RolePermissionsController( RolePermissionService rolePermissions ) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<RolePermissionCatalogDto>> Get()
        {
            OperationResult<RolePermissionCatalog> result = await rolePermissions.GetCatalogAsync( ActorId );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            RolePermissionCatalog catalog = result.Value!;
            Dictionary<Guid, string> codes = catalog.Permissions.ToDictionary(
                permission => permission.Id,
                permission => permission.Code.ToString()
            );

            return Ok( new RolePermissionCatalogDto
            {
                Roles = catalog.Roles.Select( role => new RoleGrantsDto
                {
                    Code = role.Code.ToString(),
                    Permissions = role.Permissions.Select( grant => codes[ grant.PermissionId ] ).Order().ToArray()
                } ).ToArray(),
                Permissions = catalog.Permissions.Select( permission => new PermissionDto
                {
                    Code = permission.Code.ToString(),
                    Description = permission.Description,
                    EligibleRoles = catalog.Roles
                        .Where( role => RolePermissionPolicy.CanGrant( role.Code, permission.Code ) )
                        .Select( role => role.Code.ToString() )
                        .ToArray()
                } ).ToArray()
            } );
        }

        [HttpPut( "{roleCode}/permissions/{permissionCode}" )]
        public Task<IActionResult> Grant( string roleCode, string permissionCode )
        {
            return SetGrantAsync( roleCode, permissionCode, granted: true );
        }

        [HttpDelete( "{roleCode}/permissions/{permissionCode}" )]
        public Task<IActionResult> Revoke( string roleCode, string permissionCode )
        {
            return SetGrantAsync( roleCode, permissionCode, granted: false );
        }

        private async Task<IActionResult> SetGrantAsync( string roleCode, string permissionCode, bool granted )
        {
            OperationResult result = await rolePermissions.SetGrantAsync( ActorId, roleCode, permissionCode, granted );
            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}