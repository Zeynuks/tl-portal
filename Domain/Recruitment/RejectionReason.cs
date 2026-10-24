using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class RejectionReason : Entity<Guid>
    {
        public string Code { get; private set; }
        public string Name { get; private set; }

        public static RejectionReason Create(
            string code,
            string name
        )
        {
            return new RejectionReason( Guid.NewGuid(), code, name );
        }

        private RejectionReason(
            Guid id,
            string code,
            string name
        )
        {
            Id = id;
            Code = code;
            Name = name;
        }
    }
}