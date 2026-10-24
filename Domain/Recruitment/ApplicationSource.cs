using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class ApplicationSource : Entity<Guid>
    {
        public string Code { get; private set; }
        public string Name { get; private set; }

        public static ApplicationSource Create(
            string code,
            string name
        )
        {
            return new ApplicationSource( Guid.NewGuid(), code, name );
        }

        private ApplicationSource(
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