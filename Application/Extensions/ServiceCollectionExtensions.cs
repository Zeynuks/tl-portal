using Application.CQRSInterfaces;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.Auth.Commands.Login;
using Application.UseCases.Auth.Commands.Refresh;
using Application.UseCases.Auth.Commands.Logout;
using Application.UseCases.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication( this IServiceCollection services )
        {
            services.AddSingleton( TimeProvider.System );
            services.AddScoped<AuthService>();
            services.AddScoped<CandidateInvitationService>();
            services.AddScoped<ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult>, CreateCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult>, ResendCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<RevokeCandidateInviteCommand, bool>, RevokeCandidateInviteCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<ActivateCandidateCommand, bool>, ActivateCandidateCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<LoginCommand, SessionResult>, LoginCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<RefreshCommand, SessionResult>, RefreshCommandHandler>();
            services.AddScoped<ICommandHandlerWithResult<LogoutCommand, bool>, LogoutCommandHandler>();

            return services;
        }
    }
}