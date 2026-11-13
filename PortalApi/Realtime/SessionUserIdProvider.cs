using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace PortalApi.Realtime
{
    internal sealed class SessionUserIdProvider : IUserIdProvider
    {
        public string? GetUserId( HubConnectionContext connection )
        {
            return Guid.TryParse( connection.User?.FindFirstValue( JwtRegisteredClaimNames.Sid ), out Guid id )
                ? id.ToString()
                : null;
        }
    }
}