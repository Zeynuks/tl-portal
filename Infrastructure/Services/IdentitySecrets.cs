using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Interfaces;
using Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services
{
    public sealed record JwtSettings( string Issuer, string Audience, SymmetricSecurityKey Key );

    internal sealed class IdentitySecrets( JwtSettings jwt, IPasswordHasher<User> passwords ) : IIdentitySecrets
    {
        public string GenerateToken()
        {
            return Convert.ToHexString( RandomNumberGenerator.GetBytes( 32 ) );
        }

        public string GenerateCode()
        {
            return RandomNumberGenerator
                .GetInt32( 1_000_000 )
                .ToString( "D6", CultureInfo.InvariantCulture );
        }

        public string HashToken( string token )
        {
            return Convert.ToHexString( SHA256.HashData( Encoding.UTF8.GetBytes( token ) ) );
        }

        public string HashCode( string token, string code )
        {
            byte[] payload = Encoding.UTF8.GetBytes( $"{token}:{code}" );
            return Convert.ToHexString( HMACSHA256.HashData( jwt.Key.Key, payload ) );
        }

        public bool VerifyCode( string token, string code, string hash )
        {
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString( HashCode( token, code ) ),
                Convert.FromHexString( hash )
            );
        }

        public string HashPassword( User user, AccountPassword password )
        {
            return passwords.HashPassword( user, password.Value );
        }

        public bool VerifyPassword( User user, string password )
        {
            return user.PasswordHash is not null &&
                   passwords.VerifyHashedPassword( user, user.PasswordHash, password ) !=
                   PasswordVerificationResult.Failed;
        }

        public string CreateAccessToken( RefreshSession session, DateTime expiresAt )
        {
            JwtSecurityToken token = new(
                jwt.Issuer,
                jwt.Audience,
                [
                    new Claim( JwtRegisteredClaimNames.Sub, session.AccountId.ToString() ),
                    new Claim( JwtRegisteredClaimNames.Sid, session.Id.ToString() )
                ],
                expires: expiresAt,
                signingCredentials: new SigningCredentials( jwt.Key, SecurityAlgorithms.HmacSha256 )
            );

            return new JwtSecurityTokenHandler().WriteToken( token );
        }
    }
}