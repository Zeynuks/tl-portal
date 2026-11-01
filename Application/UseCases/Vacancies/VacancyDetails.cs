using System.Diagnostics.CodeAnalysis;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies
{
    public sealed record VacancyDetails(
        Guid DepartmentId,
        Guid HiringManagerEmployeeId,
        string Title,
        string Description,
        string Requirements,
        decimal? SalaryMin,
        decimal? SalaryMax,
        string WorkMode
    )
    {
        internal bool TryGetValues( [NotNullWhen( true )] out SalaryRange? salary, out WorkMode mode )
        {
            mode = default;
            salary = null;

            return !string.IsNullOrWhiteSpace( Title ) &&
                   !string.IsNullOrWhiteSpace( Description ) &&
                   !string.IsNullOrWhiteSpace( Requirements ) &&
                   Enum.TryParse( WorkMode, ignoreCase: true, out mode ) &&
                   string.Equals( WorkMode, mode.ToString(), StringComparison.OrdinalIgnoreCase ) &&
                   SalaryRange.TryCreate( SalaryMin, SalaryMax, out salary );
        }
    }
}