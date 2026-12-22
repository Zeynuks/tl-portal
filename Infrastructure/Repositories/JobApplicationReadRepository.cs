using Application.UseCases.Employees;
using Application.UseCases.JobApplications;
using Domain.Identity;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class JobApplicationReadRepository( TlPortalDbContext db ) : IJobApplicationReadRepository
    {
        public async Task<IReadOnlyList<StaffJobApplicationSummary>> ListStaffAsync(
            Guid actorId,
            bool isAdmin,
            Guid? vacancyId,
            Guid? candidateId,
            Guid? stageId,
            bool activeOnly,
            int offset,
            int limit
        )
        {
            IQueryable<JobApplication> applications =
                JobApplicationAccess.ForStaff( db, actorId, isAdmin, canWrite: false );
            if ( vacancyId is { } id )
            {
                applications = applications.Where( application => application.VacancyId == id );
            }

            if ( candidateId is { } personId )
            {
                applications = applications.Where( application => application.CandidateId == personId );
            }

            if ( activeOnly )
            {
                applications = applications.Where( application => application.Decision == null );
            }

            if ( stageId is { } currentStageId )
            {
                applications = applications.Where( application =>
                    application.StageHistory.OrderByDescending( transition => transition.SequenceNumber )
                        .Select( transition => ( Guid? )transition.ToStageId )
                        .FirstOrDefault() == currentStageId );
            }

            return await StaffSummaries( Page( applications, offset, limit ) ).ToArrayAsync();
        }

        public async Task<IReadOnlyList<KanbanColumnResult>?> GetKanbanAsync(
            Guid vacancyId,
            Guid actorId,
            bool isAdmin
        )
        {
            IQueryable<JobApplication> visible = JobApplicationAccess.ForStaff( db, actorId, isAdmin, canWrite: false )
                .Where( application => application.VacancyId == vacancyId );
            bool canSeeVacancy = await VacancyAccess.ForActor( db, actorId, isAdmin )
                .AnyAsync( vacancy => vacancy.Id == vacancyId );
            if ( !canSeeVacancy && !await visible.AnyAsync() )
            {
                return null;
            }

            Dictionary<Guid, int> activeCounts = await (
                from application in visible
                where application.Decision == null
                from transition in application.StageHistory.OrderByDescending( entry => entry.SequenceNumber ).Take( 1 )
                group transition by transition.ToStageId
                into stage
                select new
                {
                    StageId = stage.Key,
                    Count = stage.Count()
                }
            ).ToDictionaryAsync( stage => stage.StageId, stage => stage.Count );

            KanbanColumnResult[] stages = await db.PipelineStages
                .Where( stage => stage.VacancyId == vacancyId && stage.ArchivedAt == null )
                .OrderBy( stage => stage.Position )
                .Select( stage => new KanbanColumnResult( stage.Id, stage.Name, stage.Position, 0 ) )
                .ToArrayAsync();

            return stages.Select( stage => stage with
                {
                    ActiveCount = activeCounts.GetValueOrDefault( stage.StageId )
                } )
                .ToArray();
        }

        public async Task<StaffJobApplicationDetail?> GetStaffAsync( Guid id, Guid actorId, bool isAdmin )
        {
            IQueryable<JobApplication> applications = JobApplicationAccess
                .ForStaff( db, actorId, isAdmin, canWrite: false )
                .Where( application => application.Id == id );
            StaffJobApplicationSummary? summary = await StaffSummaries( applications ).SingleOrDefaultAsync();
            if ( summary is null )
            {
                return null;
            }

            Guid? reasonId = await applications.Select( application => application.Decision == null
                ? null
                : application.Decision.RejectionReasonId ).SingleOrDefaultAsync();
            StaffJobApplicationStageView[] history = await History( applications )
                .Select( row => new StaffJobApplicationStageView(
                    new JobApplicationStageView(
                        row.Transition.FromStageId,
                        row.FromStageName,
                        row.Transition.ToStageId,
                        row.ToStageName,
                        row.Transition.SequenceNumber,
                        row.Transition.ChangedAt
                    ),
                    row.Transition.ChangedByAccountId,
                    row.Transition.Feedback
                ) )
                .ToArrayAsync();

            return new StaffJobApplicationDetail( summary, reasonId, history );
        }

        public async Task<IReadOnlyList<JobApplicationSummary>> ListCandidateAsync( Guid actorId, int offset,
            int limit )
        {
            return await Summaries( Page( JobApplicationAccess.ForCandidate( db, actorId ), offset, limit ) )
                .Select( row => row.Summary )
                .ToArrayAsync();
        }

        public async Task<CandidateJobApplicationDetail?> GetCandidateAsync( Guid id, Guid actorId )
        {
            IQueryable<JobApplication> applications = JobApplicationAccess.ForCandidate( db, actorId )
                .Where( application => application.Id == id );
            JobApplicationSummary? summary = await Summaries( applications )
                .Select( row => row.Summary )
                .SingleOrDefaultAsync();
            if ( summary is null )
            {
                return null;
            }

            JobApplicationStageView[] history = await History( applications )
                .Select( row => new JobApplicationStageView(
                    row.Transition.FromStageId,
                    row.FromStageName,
                    row.Transition.ToStageId,
                    row.ToStageName,
                    row.Transition.SequenceNumber,
                    row.Transition.ChangedAt
                ) )
                .ToArrayAsync();

            var contacts = await (
                from application in applications
                from employee in db.EmployeeProfiles.Where( employee =>
                    employee.Id == application.RecruiterEmployeeId || employee.Id == application.MentorEmployeeId )
                join account in db.Accounts on employee.AccountId equals account.Id
                join assignment in db.AccountRoles on account.Id equals assignment.AccountId
                join role in db.Roles on assignment.RoleId equals role.Id
                where account.Status == UserStatus.Active &&
                      ( ( role.Code == RoleName.Recruiter && employee.Id == application.RecruiterEmployeeId ) ||
                        ( role.Code == RoleName.Mentor && employee.Id == application.MentorEmployeeId ) )
                select new
                {
                    role.Code,
                    Contact = new JobApplicationContact(
                        EF.Property<string>( employee, "FirstName" ),
                        EF.Property<string>( employee, "LastName" ),
                        account.Email.Value,
                        employee.Phone
                    )
                }
            ).ToArrayAsync();

            return new CandidateJobApplicationDetail(
                summary,
                history,
                contacts.SingleOrDefault( contact => contact.Code == RoleName.Recruiter )?.Contact,
                contacts.SingleOrDefault( contact => contact.Code == RoleName.Mentor )?.Contact
            );
        }

        public async Task<IReadOnlyList<RejectionReasonResult>> ListRejectionReasonsAsync()
        {
            return await db.RejectionReasons.OrderBy( reason => reason.Name )
                .Select( reason => new RejectionReasonResult( reason.Id, reason.Code, reason.Name ) )
                .ToArrayAsync();
        }

        public async Task<IReadOnlyList<ApplicationNoteResult>?> ListNotesAsync(
            Guid applicationId,
            Guid actorId,
            bool isAdmin,
            int offset,
            int limit
        )
        {
            IQueryable<JobApplication> applications = JobApplicationAccess
                .ForStaff( db, actorId, isAdmin, canWrite: false )
                .Where( application => application.Id == applicationId );
            if ( !await applications.AnyAsync() )
            {
                return null;
            }

            return await db.ApplicationNotes
                .Where( note => applications.Any( application => application.Id == note.ApplicationId ) )
                .OrderBy( note => note.CreatedAt )
                .ThenBy( note => note.Id )
                .Skip( offset )
                .Take( limit )
                .Select( note => new ApplicationNoteResult( note.Id, note.AuthorAccountId, note.Body, note.CreatedAt ) )
                .ToArrayAsync();
        }

        private static IQueryable<JobApplication> Page( IQueryable<JobApplication> applications, int offset, int limit )
        {
            return applications.OrderByDescending( application => application.CreatedAt )
                .ThenBy( application => application.Id )
                .Skip( offset )
                .Take( limit );
        }

        private IQueryable<SummaryRow> Summaries( IQueryable<JobApplication> applications )
        {
            return
                from application in applications
                join vacancy in db.Vacancies.IgnoreQueryFilters() on application.VacancyId equals vacancy.Id
                from latest in application.StageHistory.OrderByDescending( stage => stage.SequenceNumber ).Take( 1 )
                join stage in db.PipelineStages on latest.ToStageId equals stage.Id
                orderby application.CreatedAt descending, application.Id
                select new SummaryRow
                {
                    Application = application,
                    Summary = new JobApplicationSummary(
                        application.Id,
                        vacancy.Id,
                        vacancy.Title,
                        stage.Id,
                        stage.Name,
                        latest.SequenceNumber,
                        application.Decision == null ? null : application.Decision.Outcome
                    )
                };
        }

        private IQueryable<StaffJobApplicationSummary> StaffSummaries( IQueryable<JobApplication> applications )
        {
            return
                from row in Summaries( applications )
                join candidate in db.Candidates on row.Application.CandidateId equals candidate.Id
                orderby row.Application.CreatedAt descending, row.Application.Id
                select new StaffJobApplicationSummary(
                    row.Summary,
                    candidate.Id,
                    EF.Property<string>( candidate, "FirstName" ),
                    EF.Property<string>( candidate, "LastName" ),
                    row.Application.SourceId,
                    row.Application.RecruiterEmployeeId,
                    row.Application.MentorEmployeeId
                );
        }

        private IQueryable<HistoryRow> History( IQueryable<JobApplication> applications )
        {
            return
                from application in applications
                from transition in application.StageHistory
                join toStage in db.PipelineStages on transition.ToStageId equals toStage.Id
                join fromStage in db.PipelineStages on transition.FromStageId equals fromStage.Id into fromStages
                from previous in fromStages.DefaultIfEmpty()
                orderby transition.SequenceNumber
                select new HistoryRow
                {
                    Transition = transition,
                    FromStageName = previous == null ? null : previous.Name,
                    ToStageName = toStage.Name
                };
        }

        private sealed class SummaryRow
        {
            public required JobApplication Application { get; init; }
            public required JobApplicationSummary Summary { get; init; }
        }

        private sealed class HistoryRow
        {
            public required ApplicationStageEvent Transition { get; init; }
            public string? FromStageName { get; init; }
            public required string ToStageName { get; init; }
        }

        public async Task<EmployeeOptionResult[]?> ListAssignedRecruitersAsync(
            Guid vacancyId,
            Guid actorId,
            bool isAdmin
        )
        {
            if ( !await VacancyAccess.ForActor( db, actorId, isAdmin ).AnyAsync( item => item.Id == vacancyId ) )
            {
                return null;
            }

            return await ActiveEmployees.WithRole( db, RoleName.Recruiter )
                .Where( employee => db.VacancyRecruiters.Any( assignment =>
                    assignment.VacancyId == vacancyId && assignment.EmployeeId == employee.Id ) )
                .OrderBy( employee => EF.Property<string>( employee, "LastName" ) )
                .ThenBy( employee => EF.Property<string>( employee, "FirstName" ) )
                .ThenBy( employee => employee.Id )
                .Select( employee => new EmployeeOptionResult(
                    employee.Id,
                    EF.Property<string>( employee, "FirstName" ) + " " + EF.Property<string>( employee, "LastName" )
                ) )
                .ToArrayAsync();
        }
    }
}