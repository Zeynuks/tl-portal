using Domain.Identity;

namespace Application.Interfaces
{
    public interface IIdentitySecrets
    {
        string GenerateToken();
        string GenerateCode();
        string HashToken( string token );
        string HashCode( string token, string code );
        bool VerifyCode( string token, string code, string hash );
        string HashPassword( User user, AccountPassword password );
        bool VerifyPassword( User user, string password );
        string CreateAccessToken( User user, DateTime expiresAt );
    }

    public interface IInvitationSender
    {
        Task SendAsync( string email, string token, string code );
    }
}