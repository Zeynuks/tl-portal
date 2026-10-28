using System.Net.Mail;
using Application.CQRSInterfaces;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    internal sealed class MailpitInvitationSender( IConfiguration configuration ) : IInvitationSender
    {
        public async Task SendAsync( string email, string token, string code )
        {
            string activationUrl =
                configuration[ "Mailpit:ActivationUrl" ] ?? "https://localhost:7049/swagger/index.html";
            string link = $"{activationUrl.TrimEnd( '#' )}#token={Uri.EscapeDataString( token )}";
            using MailMessage message = new(
                configuration[ "Mailpit:From" ] ?? "noreply@tlportal.local",
                email,
                "Приглашение в TL Portal",
                $"Ссылка: {link}\nКод подтверждения: {code}"
            );
            using SmtpClient client = new(
                configuration[ "Mailpit:Host" ] ?? "127.0.0.1",
                configuration.GetValue( "Mailpit:Port", 1025 )
            );

            try
            {
                using CancellationTokenSource timeout = new( TimeSpan.FromSeconds( 10 ) );
                await client.SendMailAsync( message, timeout.Token );
            }
            catch ( Exception error ) when ( error is SmtpException or OperationCanceledException )
            {
                throw new InvitationDeliveryException();
            }
        }
    }
}