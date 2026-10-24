using System.Diagnostics.CodeAnalysis;

namespace Domain.Identity
{
    public sealed class AccountPassword
    {
        public string Value { get; }

        private AccountPassword( string value )
        {
            Value = value;
        }

        public static bool TryCreate( string? value, [NotNullWhen( true )] out AccountPassword? password )
        {
            if ( string.IsNullOrWhiteSpace( value ) || value.Length is < 12 or > 128 )
            {
                password = null;

                return false;
            }

            password = new AccountPassword( value );

            return true;
        }
    }
}