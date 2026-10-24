namespace Domain.Recruitment
{
    public sealed record SalaryRange
    {
        public decimal? Minimum { get; }
        public decimal? Maximum { get; }

        public SalaryRange( decimal? minimum, decimal? maximum )
        {
            if ( minimum < 0 || maximum < 0 || minimum > maximum )
            {
                throw new ArgumentException( "Некорректная зарплатная вилка." );
            }

            Minimum = minimum;
            Maximum = maximum;
        }
    }
}