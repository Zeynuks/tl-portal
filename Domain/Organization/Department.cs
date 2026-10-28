using Domain.Common;

namespace Domain.Organization
{
    public sealed class Department : AggregateRoot<Guid>, ISoftDeletable
    {
        public string Name { get; private set; }
        public Guid? ManagerEmployeeId { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        public static Department Create(
            string name,
            Guid? managerEmployeeId
        )
        {
            return new Department( Guid.NewGuid(), NormalizeName( name ), managerEmployeeId );
        }

        public void Update( string name, Guid? managerEmployeeId )
        {
            Name = NormalizeName( name );
            ManagerEmployeeId = managerEmployeeId;
        }

        public void ClearManager()
        {
            ManagerEmployeeId = null;
        }

        public Result Archive( bool hasEmployeesOrVacancies, DateTime now )
        {
            if ( hasEmployeesOrVacancies )
            {
                return Result.Failure( "Сначала переведите сотрудников и архивируйте вакансии подразделения." );
            }

            DeletedAt ??= now;

            return Result.Success();
        }

        private static string NormalizeName( string name )
        {
            ArgumentException.ThrowIfNullOrWhiteSpace( name );
            return name.Trim();
        }

        private Department(
            Guid id,
            string name,
            Guid? managerEmployeeId
        )
        {
            Id = id;
            Name = name;
            ManagerEmployeeId = managerEmployeeId;
        }
    }
}