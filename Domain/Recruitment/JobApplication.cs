using Domain.Common;

namespace Domain.Recruitment
{
    public sealed class JobApplication : AggregateRoot<Guid>
    {
        public Guid CandidateId { get; private set; }
        public Guid VacancyId { get; private set; }
        public Guid SourceId { get; private set; }
        public Guid RecruiterEmployeeId { get; private set; }
        public Guid MentorEmployeeId { get; private set; }

        private JobApplication(
            Guid id,
            Guid candidateId,
            Guid vacancyId,
            Guid sourceId,
            Guid recruiterEmployeeId,
            Guid mentorEmployeeId
        )
        {
            Id = id;
            CandidateId = candidateId;
            VacancyId = vacancyId;
            SourceId = sourceId;
            RecruiterEmployeeId = recruiterEmployeeId;
            MentorEmployeeId = mentorEmployeeId;
        }

        private readonly List<ApplicationStageEvent> _stageHistory = [ ];

        public IReadOnlyCollection<ApplicationStageEvent> StageHistory => _stageHistory.AsReadOnly();
        public long Revision { get; private set; }
        public ApplicationDecision? Decision { get; private set; }

        public static Result<JobApplication> Create(
            Guid candidateId,
            Vacancy vacancy,
            Guid sourceId,
            Guid recruiterEmployeeId,
            Guid mentorEmployeeId,
            Guid changedByAccountId,
            DateTime now )
        {
            PipelineStage? initialStage = vacancy.Stages
                .Where( stage => stage.ArchivedAt is null )
                .MinBy( stage => stage.Position );

            if ( vacancy.Status != VacancyStatus.Open || vacancy.DeletedAt is not null || initialStage is null )
            {
                return Result.Failure<JobApplication>( "Для отклика нужна открытая вакансия с доступным этапом." );
            }

            if ( vacancy.Recruiters.All( recruiter => recruiter.EmployeeId != recruiterEmployeeId ) )
            {
                return Result.Failure<JobApplication>( "Рекрутер должен быть назначен на вакансию." );
            }

            JobApplication application = new(
                Guid.NewGuid(),
                candidateId,
                vacancy.Id,
                sourceId,
                recruiterEmployeeId,
                mentorEmployeeId
            );
            application._stageHistory.Add(
                ApplicationStageEvent.Create(
                    application.Id,
                    null,
                    initialStage.Id,
                    1,
                    changedByAccountId,
                    now,
                    null
                )
            );

            return Result<JobApplication>.Success( application );
        }

        public Result MoveTo(
            PipelineStage currentStage,
            PipelineStage stage,
            int expectedSequence,
            Guid changedByAccountId,
            DateTime now,
            string? feedback = null
        )
        {
            ApplicationStageEvent? previous = _stageHistory.MaxBy( entry => entry.SequenceNumber );
            if ( Decision is not null || stage.VacancyId != VacancyId || stage.ArchivedAt is not null
                 || previous is null || previous.ToStageId != currentStage.Id ||
                 previous.SequenceNumber != expectedSequence || previous.ToStageId == stage.Id )
            {
                return Result.Failure( "Переход на выбранный этап недоступен." );
            }

            string? transitionFeedback = string.IsNullOrWhiteSpace( feedback ) ? null : feedback.Trim();

            Revision++;
            _stageHistory.Add(
                ApplicationStageEvent.Create(
                    Id,
                    previous.ToStageId,
                    stage.Id,
                    previous.SequenceNumber + 1,
                    changedByAccountId,
                    now,
                    transitionFeedback
                )
            );

            if ( stage.Position > currentStage.Position )
            {
                RaiseDomainEvent( new JobApplicationAdvanced(
                    Id, CandidateId, stage.Id, stage.Name, previous.SequenceNumber + 1, now
                ) );
            }

            return Result.Success();
        }

        public Result AddStageFeedback( int sequence, Guid actorId, string feedback )
        {
            ApplicationStageEvent? transition = _stageHistory.SingleOrDefault(
                entry => entry.SequenceNumber == sequence
            );
            if ( transition is null )
            {
                return Result.Failure( "Переход не найден." );
            }

            Result result = transition.AddFeedback( actorId, feedback );
            if ( result.IsSuccess )
            {
                Revision++;
            }

            return result;
        }

        public Result Finalize( ApplicationOutcome outcome, Guid? reasonId, Guid decidedByAccountId, DateTime now )
        {
            if ( Decision is not null || !Enum.IsDefined( outcome )
                                      || outcome == ApplicationOutcome.Rejected != reasonId.HasValue )
            {
                return Result.Failure( "Финальное решение недоступно или причина отказа некорректна." );
            }

            Revision++;
            Decision = new ApplicationDecision( Id, outcome, reasonId, decidedByAccountId, now );

            return Result.Success();
        }
    }
}