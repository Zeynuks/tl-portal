using Application.CQRSInterfaces;
using Application.UseCases.Auth.Commands.Login;
using Application.UseCases.Auth.Commands.Logout;
using Application.UseCases.Auth.Commands.Refresh;
using Application.UseCases.Auth;
using Application.UseCases.CandidateDocuments.Commands.DeleteCandidateDocument;
using Application.UseCases.CandidateDocuments.Commands.UploadCandidateDocument;
using Application.UseCases.CandidateDocuments.Queries.DownloadCandidateDocument;
using Application.UseCases.CandidateDocuments.Queries.ListCandidateDocuments;
using Application.UseCases.CandidateDocuments;
using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate;
using Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite;
using Application.UseCases.CandidateInvitations.Queries.GetLatestInvitation;
using Application.UseCases.CandidateInvitations;
using Application.UseCases.Candidates.Commands.BlockCandidate;
using Application.UseCases.Candidates.Commands.CreateCandidate;
using Application.UseCases.Candidates.Commands.RemoveCandidate;
using Application.UseCases.Candidates.Commands.UnblockCandidate;
using Application.UseCases.Candidates.Commands.UpdateCandidate;
using Application.UseCases.Candidates.Commands.UpdateOwnCandidateProfile;
using Application.UseCases.Candidates.Queries.GetCandidate;
using Application.UseCases.Candidates.Queries.GetOwnCandidateProfile;
using Application.UseCases.Candidates.Queries.ListCandidates;
using Application.UseCases.Candidates;
using Application.UseCases.Chats.Commands.MarkChatRead;
using Application.UseCases.Chats.Commands.SendChatMessage;
using Application.UseCases.Chats.Commands.SendChatMessageWithAttachments;
using Application.UseCases.Chats.Queries.DownloadChatAttachment;
using Application.UseCases.Chats.Queries.GetChat;
using Application.UseCases.Chats.Queries.ListChatMessages;
using Application.UseCases.Chats;
using Application.UseCases.Departments.Commands.ArchiveDepartment;
using Application.UseCases.Departments.Commands.CreateDepartment;
using Application.UseCases.Departments.Commands.UpdateDepartment;
using Application.UseCases.Departments.Queries.GetDepartment;
using Application.UseCases.Departments.Queries.ListDepartments;
using Application.UseCases.Departments.Queries.ListHiringManagers;
using Application.UseCases.Departments.Queries.ListVacancyDepartments;
using Application.UseCases.Departments;
using Application.UseCases.Employees.Commands.ArchiveEmployee;
using Application.UseCases.Employees.Commands.BlockEmployee;
using Application.UseCases.Employees.Commands.CreateEmployee;
using Application.UseCases.Employees.Commands.UnblockEmployee;
using Application.UseCases.Employees.Commands.UpdateEmployee;
using Application.UseCases.Employees.Queries.GetEmployee;
using Application.UseCases.Employees.Queries.ListEmployees;
using Application.UseCases.Employees;
using Application.UseCases.Files;
using Application.UseCases.Identity.Queries.GetCurrentAccount;
using Application.UseCases.Identity;
using Application.UseCases.JobApplications.Commands.AddStageFeedback;
using Application.UseCases.JobApplications.Commands.CreateApplicationNote;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Application.UseCases.JobApplications.Commands.DecideJobApplication;
using Application.UseCases.JobApplications.Commands.MoveJobApplication;
using Application.UseCases.JobApplications.Queries.GetOwnJobApplication;
using Application.UseCases.JobApplications.Queries.GetStaffJobApplication;
using Application.UseCases.JobApplications.Queries.GetVacancyKanban;
using Application.UseCases.JobApplications.Queries.ListApplicationNotes;
using Application.UseCases.JobApplications.Queries.ListApplicationSources;
using Application.UseCases.JobApplications.Queries.ListAssignedRecruiters;
using Application.UseCases.JobApplications.Queries.ListCandidateMentors;
using Application.UseCases.JobApplications.Queries.ListOwnJobApplications;
using Application.UseCases.JobApplications.Queries.ListRejectionReasons;
using Application.UseCases.JobApplications.Queries.ListStaffJobApplications;
using Application.UseCases.JobApplications;
using Application.UseCases.Vacancies.Commands.AddPipelineStage;
using Application.UseCases.Vacancies.Commands.ArchivePipelineStage;
using Application.UseCases.Vacancies.Commands.ArchiveVacancy;
using Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.ChangeVacancyStatus;
using Application.UseCases.Vacancies.Commands.CreateVacancy;
using Application.UseCases.Vacancies.Commands.MovePipelineStage;
using Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.RenamePipelineStage;
using Application.UseCases.Vacancies.Commands.UpdateVacancy;
using Application.UseCases.Vacancies.Queries.GetVacancy;
using Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters;
using Application.UseCases.Vacancies.Queries.ListPipelineStages;
using Application.UseCases.Vacancies.Queries.ListVacancies;
using Application.UseCases.Vacancies;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication( this IServiceCollection services )
        {
            services.AddSingleton( TimeProvider.System );
            services.AddScoped<SessionIssuer>();
            services.AddScoped<RolePermissionService>();
            services.AddScoped<AvatarService>();
            services.AddScoped<CandidateAccountOperations>();
            services.AddScoped<InvitationIssuer>();
            services.AddScoped<
                ICommandHandler<UnblockCandidateCommand>,
                UnblockCandidateCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<BlockCandidateCommand>,
                BlockCandidateCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<RemoveCandidateCommand>,
                RemoveCandidateCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<UpdateCandidateCommand, CandidateResult>,
                UpdateCandidateCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetLatestInvitationQuery, InvitationStateResult>,
                GetLatestInvitationQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListAssignedRecruitersQuery, EmployeeOptionResult[]>,
                ListAssignedRecruitersQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListVacancyDepartmentsQuery, DepartmentOptionResult[]>,
                ListVacancyDepartmentsQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListHiringManagersQuery, EmployeeOptionResult[]>,
                ListHiringManagersQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetCurrentAccountQuery, CurrentAccountResult>,
                GetCurrentAccountQueryHandler
            >();
            services.AddScoped<ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult>,
                CreateCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult>,
                ResendCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandler<RevokeCandidateInviteCommand>,
                RevokeCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandler<ActivateCandidateCommand>,
                ActivateCandidateCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<LoginCommand, SessionResult>, LoginCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<RefreshCommand, SessionResult>, RefreshCommandHandler>();
            services.AddScoped<ICommandHandler<LogoutCommand>, LogoutCommandHandler>();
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
                .AddScoped<ICommandHandler<ArchiveDepartmentCommand>,
                    ArchiveDepartmentCommandHandler>();
            services.AddScoped<EmployeeAccountOperations>();
            services.AddScoped<ICommandHandlerWithResult<CreateEmployeeCommand, EmployeeResult>,
                CreateEmployeeCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<UpdateEmployeeCommand, EmployeeResult>,
                UpdateEmployeeCommandHandler>();
            services.AddScoped<ICommandHandler<BlockEmployeeCommand>, BlockEmployeeCommandHandler>();
            services
                .AddScoped<ICommandHandler<UnblockEmployeeCommand>, UnblockEmployeeCommandHandler>();
            services
                .AddScoped<ICommandHandler<ArchiveEmployeeCommand>, ArchiveEmployeeCommandHandler>();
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
                ICommandHandler<RenamePipelineStageCommand>,
                RenamePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<MovePipelineStageCommand>,
                MovePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<ArchivePipelineStageCommand>,
                ArchivePipelineStageCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<ChangeVacancyStatusCommand>,
                ChangeVacancyStatusCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListPipelineStagesQuery, IReadOnlyList<PipelineStageResult>>,
                ListPipelineStagesQueryHandler
            >();

            services
                .AddScoped<ICommandHandler<AssignVacancyRecruiterCommand>,
                    AssignVacancyRecruiterCommandHandler>();
            services
                .AddScoped<ICommandHandler<RemoveVacancyRecruiterCommand>,
                    RemoveVacancyRecruiterCommandHandler>();
            services.AddScoped<ICommandHandler<ArchiveVacancyCommand>, ArchiveVacancyCommandHandler>();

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

            services.AddScoped<
                ICommandHandlerWithResult<CreateApplicationNoteCommand, ApplicationNoteResult>,
                CreateApplicationNoteCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListApplicationNotesQuery, IReadOnlyList<ApplicationNoteResult>>,
                ListApplicationNotesQueryHandler
            >();
            services.AddScoped<
                ICommandHandler<AddStageFeedbackCommand>,
                AddStageFeedbackCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<MoveJobApplicationCommand>,
                MoveJobApplicationCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<DecideJobApplicationCommand>,
                DecideJobApplicationCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListStaffJobApplicationsQuery, IReadOnlyList<StaffJobApplicationSummary>>,
                ListStaffJobApplicationsQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetStaffJobApplicationQuery, StaffJobApplicationDetail>,
                GetStaffJobApplicationQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListOwnJobApplicationsQuery, IReadOnlyList<JobApplicationSummary>>,
                ListOwnJobApplicationsQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetOwnJobApplicationQuery, CandidateJobApplicationDetail>,
                GetOwnJobApplicationQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListRejectionReasonsQuery, IReadOnlyList<RejectionReasonResult>>,
                ListRejectionReasonsQueryHandler
            >();

            services.AddScoped<
                IQueryHandlerWithResult<GetVacancyKanbanQuery, IReadOnlyList<KanbanColumnResult>>,
                GetVacancyKanbanQueryHandler
            >();

            services.AddScoped<
                IQueryHandlerWithResult<GetChatQuery, ChatSummaryResult>,
                GetChatQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListChatMessagesQuery, IReadOnlyList<ChatMessageResult>>,
                ListChatMessagesQueryHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<SendChatMessageCommand, ChatMessageResult>,
                SendChatMessageCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<MarkChatReadCommand>,
                MarkChatReadCommandHandler
            >();

            services.AddScoped<
                ICommandHandlerWithResult<UploadCandidateDocumentCommand, CandidateDocumentResult>,
                UploadCandidateDocumentCommandHandler
            >();
            services.AddScoped<
                ICommandHandler<DeleteCandidateDocumentCommand>,
                DeleteCandidateDocumentCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListCandidateDocumentsQuery, IReadOnlyList<CandidateDocumentResult>>,
                ListCandidateDocumentsQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<DownloadCandidateDocumentQuery, FileDownload>,
                DownloadCandidateDocumentQueryHandler
            >();

            services.AddScoped<ChatMessageWriter>();
            services.AddScoped<
                ICommandHandlerWithResult<SendChatMessageWithAttachmentsCommand, ChatMessageResult>,
                SendChatMessageWithAttachmentsCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<DownloadChatAttachmentQuery, FileDownload>,
                DownloadChatAttachmentQueryHandler
            >();

            services.AddScoped<
                ICommandHandlerWithResult<CreateCandidateCommand, CandidateResult>,
                CreateCandidateCommandHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<UpdateOwnCandidateProfileCommand, CandidateResult>,
                UpdateOwnCandidateProfileCommandHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<ListCandidatesQuery, IReadOnlyList<CandidateResult>>,
                ListCandidatesQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetCandidateQuery, CandidateResult>,
                GetCandidateQueryHandler
            >();
            services.AddScoped<
                IQueryHandlerWithResult<GetOwnCandidateProfileQuery, CandidateResult>,
                GetOwnCandidateProfileQueryHandler
            >();
            services.AddScoped<
                ICommandHandlerWithResult<InviteExistingCandidateCommand, InvitationResult>,
                InviteExistingCandidateCommandHandler
            >();

            return services;
        }
    }
}