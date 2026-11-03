using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class PipelineStage : Entity<Guid>
    {
        public Guid VacancyId { get; private set; }
        public string Name { get; private set; }
        public int Position { get; private set; }
        public DateTime? ArchivedAt { get; private set; }

        internal static PipelineStage Create(
            Guid vacancyId,
            string name,
            int position
        )
        {
            return new PipelineStage( Guid.NewGuid(), vacancyId, name, position );
        }

        private PipelineStage(
            Guid id,
            Guid vacancyId,
            string name,
            int position
        )
        {
            ArgumentException.ThrowIfNullOrWhiteSpace( name );
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero( position );
            Id = id;
            VacancyId = vacancyId;
            Name = name.Trim();
            Position = position;
        }

        internal void Rename( string name )
        {
            ArgumentException.ThrowIfNullOrWhiteSpace( name );
            Name = name.Trim();
        }

        internal void MoveTo( int position )
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero( position );
            Position = position;
        }

        internal void Archive( DateTime now )
        {
            ArchivedAt ??= now;
        }
    }
}