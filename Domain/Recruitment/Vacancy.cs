using System.Diagnostics.CodeAnalysis;
using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class Vacancy : AggregateRoot<Guid>, ISoftDeletable
    {
        private readonly List<VacancyRecruiter> _recruiters = [ ];

        public IReadOnlyCollection<VacancyRecruiter> Recruiters => _recruiters.AsReadOnly();

        public Guid DepartmentId { get; private set; }
        public Guid HiringManagerEmployeeId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Requirements { get; private set; }
        public SalaryRange Salary { get; private set; }
        private decimal? SalaryMin => Salary.Minimum;
        private decimal? SalaryMax => Salary.Maximum;
        public WorkMode WorkMode { get; private set; }
        public VacancyStatus Status { get; private set; } = VacancyStatus.Draft;
        public DateTime? DeletedAt { get; private set; }

        public static Vacancy Create(
            Guid departmentId,
            Guid hiringManagerEmployeeId,
            string title,
            string description,
            string requirements,
            SalaryRange salary,
            WorkMode workMode
        )
        {
            return new Vacancy(
                Guid.NewGuid(),
                departmentId,
                hiringManagerEmployeeId,
                title,
                description,
                requirements,
                salary.Minimum,
                salary.Maximum,
                workMode
            );
        }

        private Vacancy(
            Guid id,
            Guid departmentId,
            Guid hiringManagerEmployeeId,
            string title,
            string description,
            string requirements,
            decimal? salaryMin,
            decimal? salaryMax,
            WorkMode workMode
        )
        {
            Id = id;
            UpdateDetails(
                departmentId,
                hiringManagerEmployeeId,
                title,
                description,
                requirements,
                new SalaryRange( salaryMin, salaryMax ),
                workMode
            );
        }

        [MemberNotNull( nameof( Title ), nameof( Description ), nameof( Requirements ), nameof( Salary ) )]
        public void UpdateDetails(
            Guid departmentId,
            Guid hiringManagerEmployeeId,
            string title,
            string description,
            string requirements,
            SalaryRange salary,
            WorkMode workMode
        )
        {
            ArgumentException.ThrowIfNullOrWhiteSpace( title );
            if ( !Enum.IsDefined( workMode ) )
            {
                throw new ArgumentOutOfRangeException( nameof( workMode ) );
            }

            DepartmentId = departmentId;
            HiringManagerEmployeeId = hiringManagerEmployeeId;
            Title = title.Trim();
            Description = description.Trim();
            Requirements = requirements.Trim();
            Salary = salary;
            WorkMode = workMode;
        }

        private readonly List<PipelineStage> _stages = [ ];

        public IReadOnlyCollection<PipelineStage> Stages => _stages.AsReadOnly();

        public Result<PipelineStage> AddStage( string name, int position )
        {
            if ( string.IsNullOrWhiteSpace( name ) || position <= 0 ||
                 _stages.Any( stage => stage.Position == position ) )
            {
                return Result.Failure<PipelineStage>( "Укажите название этапа и свободную положительную позицию." );
            }

            PipelineStage stage = PipelineStage.Create( Id, name, position );
            _stages.Add( stage );

            return Result<PipelineStage>.Success( stage );
        }

        public Result RenameStage( Guid stageId, string name )
        {
            PipelineStage? stage = _stages.Find( item => item.Id == stageId );
            if ( stage is null || stage.ArchivedAt is not null || string.IsNullOrWhiteSpace( name ) )
            {
                return Result.Failure( "Укажите существующий этап и его новое название." );
            }

            stage.Rename( name );

            return Result.Success();
        }

        public Result MoveStage( Guid stageId, int position )
        {
            PipelineStage? stage = _stages.Find( item => item.Id == stageId );
            if ( stage is null || stage.ArchivedAt is not null || position <= 0 ||
                 _stages.Any( item => item.Id != stageId && item.Position == position ) )
            {
                return Result.Failure( "Этап или позиция недоступны." );
            }

            stage.MoveTo( position );

            return Result.Success();
        }

        public Result ArchiveStage( Guid stageId, bool hasActiveApplications, DateTime now )
        {
            PipelineStage? stage = _stages.Find( item => item.Id == stageId );
            if ( stage is null || hasActiveApplications )
            {
                return Result.Failure( "Архивировать можно только этап без активных откликов." );
            }

            if ( Status == VacancyStatus.Open && !_stages.Any( item => item.Id != stageId && item.ArchivedAt is null ) )
            {
                return Result.Failure( "У открытой вакансии должен оставаться доступный этап." );
            }

            stage.Archive( now );

            return Result.Success();
        }

        public Result Open()
        {
            if ( DeletedAt is not null || Status == VacancyStatus.Closed ||
                 !_stages.Any( stage => stage.ArchivedAt is null ) )
            {
                return Result.Failure( "Открыть можно только доступную вакансию с этапами." );
            }

            Status = VacancyStatus.Open;

            return Result.Success();
        }

        public Result Pause()
        {
            if ( Status != VacancyStatus.Open )
            {
                return Result.Failure( "Приостановить можно только открытую вакансию." );
            }

            Status = VacancyStatus.Paused;

            return Result.Success();
        }

        public Result Close()
        {
            Status = VacancyStatus.Closed;

            return Result.Success();
        }

        public Result AssignRecruiter( Guid employeeId )
        {
            if ( employeeId == Guid.Empty )
            {
                return Result.Failure( "Укажите идентификатор рекрутера." );
            }

            if ( _recruiters.Any( item => item.EmployeeId == employeeId ) )
            {
                return Result.Success();
            }

            _recruiters.Add( new VacancyRecruiter( Id, employeeId ) );

            return Result.Success();
        }

        public Result RemoveRecruiter( Guid employeeId, bool hasActiveApplications )
        {
            if ( hasActiveApplications )
            {
                return Result.Failure( "У рекрутера есть активные отклики по вакансии." );
            }

            _recruiters.RemoveAll( item => item.EmployeeId == employeeId );

            return Result.Success();
        }

        public Result Archive( bool hasActiveApplications, DateTime now )
        {
            if ( hasActiveApplications )
            {
                return Result.Failure( "Архивировать можно только вакансию без активных откликов." );
            }

            Status = VacancyStatus.Closed;
            DeletedAt ??= now;

            return Result.Success();
        }
    }
}