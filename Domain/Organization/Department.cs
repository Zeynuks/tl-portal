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
            return new Department( Guid.NewGuid(), name, managerEmployeeId );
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