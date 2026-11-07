using Application.CQRSInterfaces;
using Application.UseCases.Auth;
using Application.UseCases.CandidateInvitations;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.Auth.Commands.Login;
using Application.UseCases.Auth.Commands.Refresh;
using Application.UseCases.Auth.Commands.Logout;
using Application.UseCases.Departments;
using Application.UseCases.Departments.Queries.ListDepartments;
using Application.UseCases.Departments.Queries.GetDepartment;
using Application.UseCases.Departments.Commands.CreateDepartment;
using Application.UseCases.Departments.Commands.UpdateDepartment;
using Application.UseCases.Departments.Commands.ArchiveDepartment;
using Application.UseCases.Employees;
using Application.UseCases.Employees.Commands.CreateEmployee;
using Application.UseCases.Employees.Commands.UpdateEmployee;
using Application.UseCases.Employees.Commands.BlockEmployee;
using Application.UseCases.Employees.Commands.UnblockEmployee;
using Application.UseCases.Employees.Commands.ArchiveEmployee;
using Application.UseCases.Employees.Queries.GetEmployee;
using Application.UseCases.Employees.Queries.ListEmployees;
using Application.UseCases.Vacancies;
using Application.UseCases.Vacancies.Commands.CreateVacancy;
using Application.UseCases.Vacancies.Commands.UpdateVacancy;
using Application.UseCases.Vacancies.Queries.GetVacancy;
using Application.UseCases.Vacancies.Queries.ListVacancies;
using Application.UseCases.Vacancies.Commands.AddPipelineStage;
using Application.UseCases.Vacancies.Commands.RenamePipelineStage;
using Application.UseCases.Vacancies.Commands.MovePipelineStage;
using Application.UseCases.Vacancies.Commands.ArchivePipelineStage;
using Application.UseCases.Vacancies.Commands.ChangeVacancyStatus;
using Application.UseCases.Vacancies.Queries.ListPipelineStages;
using Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.ArchiveVacancy;
using Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters;
using Application.UseCases.JobApplications;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Application.UseCases.JobApplications.Queries.ListApplicationSources;
using Application.UseCases.JobApplications.Queries.ListCandidateMentors;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication( this IServiceCollection services )
        {
            services.AddSingleton( TimeProvider.System );
            services.AddScoped<SessionIssuer>();
            services.AddScoped<InvitationIssuer>();
            services.AddScoped<ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult>,
                CreateCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult>,
                ResendCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<RevokeCandidateInviteCommand, bool>,
                RevokeCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ActivateCandidateCommand, bool>,
                ActivateCandidateCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<LoginCommand, SessionResult>, LoginCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<RefreshCommand, SessionResult>, RefreshCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<LogoutCommand, bool>, LogoutCommandHandler>();
            services.AddScoped<IQueryHandlerWithResult<ListDepartmentsQuery, IReadOnlyList<DepartmentResult>>,
                ListDepartmentsQueryHandler>();
            services
                .AddScoped<IQueryHandlerWithResult<GetDepartmentQuery, DepartmentResult>, GetDepartmentQueryHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<CreateDepartmentCommand, DepartmentResult>,
                    CreateDepartmentCommandHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<UpdateDepartmentCommand, DepartmentResult>,
                    UpdateDepartmentCommandHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<ArchiveDepartmentCommand, bool>,
                    ArchiveDepartmentCommandHandler>();
            services.AddScoped<EmployeeAccountOperations>();
            services.AddScoped<ICommandHandlerWithResult<CreateEmployeeCommand, EmployeeResult>,
                CreateEmployeeCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<UpdateEmployeeCommand, EmployeeResult>,
                UpdateEmployeeCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<BlockEmployeeCommand, bool>, BlockEmployeeCommandHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<UnblockEmployeeCommand, bool>, UnblockEmployeeCommandHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<ArchiveEmployeeCommand, bool>, ArchiveEmployeeCommandHandler>();
            services.AddScoped<IQueryHandlerWithResult<GetEmployeeQuery, EmployeeResult>, GetEmployeeQueryHandler>();
            services.AddScoped<IQueryHandlerWithResult<ListEmployeesQuery, IReadOnlyList<EmployeeResult>>,
                ListEmployeesQueryHandler>();

            services.AddScoped<
                ICommandHandlerWithResult<CreateVacancyCommand, VacancyResult>,
                CreateVacancyCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<UpdateVacancyCommand, VacancyResult>,
                UpdateVacancyCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetVacancyQuery, VacancyResult>,
                GetVacancyQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListVacanciesQuery, IReadOnlyList<VacancyResult>>,
                ListVacanciesQueryHandler
            >();

            services.AddScoped<
                ICommandHandlerWithResult<AddPipelineStageCommand, PipelineStageResult>,
                AddPipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<RenamePipelineStageCommand, bool>,
                RenamePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<MovePipelineStageCommand, bool>,
                MovePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<ArchivePipelineStageCommand, bool>,
                ArchivePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<ChangeVacancyStatusCommand, bool>,
                ChangeVacancyStatusCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListPipelineStagesQuery, IReadOnlyList<PipelineStageResult>>,
                ListPipelineStagesQueryHandler
            >();

            services
                .AddScoped<ICommandHandlerWithResult<AssignVacancyRecruiterCommand, bool>,
                    AssignVacancyRecruiterCommandHandler>();
            services
                .AddScoped<ICommandHandlerWithResult<RemoveVacancyRecruiterCommand, bool>,
                    RemoveVacancyRecruiterCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ArchiveVacancyCommand, bool>, ArchiveVacancyCommandHandler>();

            services.AddScoped<
                IQueryHandlerWithResult<ListAvailableVacancyRecruitersQuery, IReadOnlyList<VacancyRecruiterResult>>,
                ListAvailableVacancyRecruitersQueryHandler
            >();

            services.AddScoped<
                ICommandHandlerWithResult<CreateJobApplicationCommand, CreatedJobApplicationResult>,
                CreateJobApplicationCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListApplicationSourcesQuery, IReadOnlyList<ApplicationSourceResult>>,
                ListApplicationSourcesQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListCandidateMentorsQuery, IReadOnlyList<CandidateMentorResult>>,
                ListCandidateMentorsQueryHandler
            >();

            return services;
        }
    }
}