using System.Diagnostics.CodeAnalysis;

namespace Domain.Recruitment
{
    public sealed record SalaryRange
    {
        public decimal? Minimum { get; }
        public decimal? Maximum { get; }

        public SalaryRange( decimal? minimum, decimal? maximum )
        {
            if ( !IsValid( minimum, maximum ) )
            {
                throw new ArgumentException( "Некорректная зарплатная вилка." );
            }

            Minimum = minimum;
            Maximum = maximum;
        }

        public static bool TryCreate(
            decimal? minimum,
            decimal? maximum,
            [NotNullWhen( true )] out SalaryRange? salary
        )
        {
            salary = IsValid( minimum, maximum ) ? new SalaryRange( minimum, maximum ) : null;

            return salary is not null;
        }

        private static bool IsValid( decimal? minimum, decimal? maximum )
        {
            return !( minimum < 0 || maximum < 0 || minimum > maximum );
        }
    }
}