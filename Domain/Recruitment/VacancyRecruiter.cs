namespace Domain.Recruitment
{
    public sealed class VacancyRecruiter
    {
        public Guid VacancyId { get; private set; }
        public Guid EmployeeId { get; private set; }

        internal VacancyRecruiter(
            Guid vacancyId,
            Guid employeeId
        )
        {
            VacancyId = vacancyId;
            EmployeeId = employeeId;
        }
    }
}