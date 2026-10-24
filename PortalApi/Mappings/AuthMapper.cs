using Application.UseCases.Auth.Commands.Login;
using Application.UseCases.Services;
using Contracts.AuthDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class AuthMapper
    {
        public partial LoginCommand ToCommand( LoginRequest request );

        [MapperIgnoreSource( nameof( SessionResult.RefreshToken ) )]
        [MapperIgnoreSource( nameof( SessionResult.RefreshExpiresAt ) )]
        public partial SessionDto ToDto( SessionResult session );
    }
}