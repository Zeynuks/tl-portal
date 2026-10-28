using System.Diagnostics.CodeAnalysis;

namespace Domain.Common
{
    public sealed record PersonName
    {
        public const int MaxLength = 120;

        public string FirstName { get; }
        public string LastName { get; }

        private PersonName( string firstName, string lastName )
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static PersonName Create( string firstName, string lastName )
        {
            if ( !TryCreate( firstName, lastName, out PersonName? name ) )
            {
                throw new ArgumentException( $"Укажите имя и фамилию длиной до {MaxLength} символов." );
            }

            return name;
        }

        public static bool TryCreate( string? firstName, string? lastName, [NotNullWhen( true )] out PersonName? name )
        {
            string? first = firstName?.Trim();
            string? last = lastName?.Trim();
            if ( string.IsNullOrEmpty( first ) || first.Length > MaxLength ||
                 string.IsNullOrEmpty( last ) || last.Length > MaxLength )
            {
                name = null;

                return false;
            }

            name = new PersonName( first, last );

            return true;
        }
    }
}