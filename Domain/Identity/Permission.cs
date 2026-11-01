using Domain.Common;

namespace Domain.Identity
{
    public sealed class Permission : Entity<Guid>
    {
        public const string ManageCandidateInvitations = "CandidateInvitationManage";

        public const string ManageDepartments = "DepartmentManage";

        public const string ManageEmployees = "EmployeeManage";

        public const string ManageVacancies = "VacancyManage";

        public string Code { get; private set; }
        public string? Description { get; private set; }

        public static Permission Create(
            string code,
            string? description
        )
        {
            return new Permission( Guid.NewGuid(), code, description );
        }

        private Permission(
            Guid id,
            string code,
            string? description
        )
        {
            Id = id;
            Code = code;
            Description = description;
        }
    }
}