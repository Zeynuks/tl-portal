using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;

namespace Domain.Identity
{
    public sealed record EmailAddress
    {
        public const int MaxLength = 254;

        public string Value { get; }

        private EmailAddress( string value )
        {
            Value = value;
        }

        public static EmailAddress Create( string value )
        {
            if ( !TryCreate( value, out EmailAddress? email ) )
            {
                throw new ArgumentException( "Укажите корректный email.", nameof( value ) );
            }

            return email;
        }

        public static bool TryCreate( string? value, [NotNullWhen( true )] out EmailAddress? email )
        {
            string? normalized = value?.Trim().ToLowerInvariant();
            if ( string.IsNullOrEmpty( normalized ) ||
                 normalized.Length > MaxLength ||
                 !MailAddress.TryCreate( normalized, out MailAddress? parsed ) ||
                 !string.Equals( parsed.Address, normalized, StringComparison.Ordinal ) )
            {
                email = null;

                return false;
            }

            email = new EmailAddress( normalized );

            return true;
        }
    }
}