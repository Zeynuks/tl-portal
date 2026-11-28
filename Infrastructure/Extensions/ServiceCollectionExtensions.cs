using Infrastructure.Outbox;
using System.Text;
using Application;
using Application.Interfaces;
using Application.UseCases.CandidateInvitations;
using Application.UseCases.CandidateDocuments;
using Application.UseCases.Candidates;
using Application.UseCases.Departments;
using Application.UseCases.Employees;
using Application.UseCases.Files;
using Application.UseCases.Identity;
using Application.UseCases.Chats;
using Application.UseCases.JobApplications;
using Application.UseCases.Vacancies;
using Domain.Identity;
using Infrastructure.Foundation;
using Infrastructure.Foundation.Database;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure( this IServiceCollection services,
            IConfiguration configuration )
        {
            string? connection = configuration.GetConnectionString( "DefaultConnection" );
            if ( string.IsNullOrWhiteSpace( connection ) )
            {
                throw new InvalidOperationException( "Configure ConnectionStrings:DefaultConnection." );
            }

            string? issuer = configuration[ "JwtOptions:Issuer" ];
            string? audience = configuration[ "JwtOptions:Audience" ];
            if ( string.IsNullOrWhiteSpace( issuer ) || string.IsNullOrWhiteSpace( audience ) )
            {
                throw new InvalidOperationException( "Configure JwtOptions:Issuer and JwtOptions:Audience." );
            }

            string secret = configuration[ "JwtOptions:Secret" ] ?? string.Empty;
            if ( Encoding.UTF8.GetByteCount( secret ) < 32 )
            {
                throw new InvalidOperationException( "JwtOptions:Secret must contain at least 32 bytes." );
            }

            services.AddDbContext<TlPortalDbContext>( options => options.UseNpgsql(
                connection,
                postgres => postgres.SetPostgresVersion( 16, 0 )
            ) );
            services.AddS3Storage( configuration );
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IOutbox, EfOutbox>();
            services.AddScoped<IAvatarRepository, AvatarRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRefreshSessionRepository, RefreshSessionRepository>();
            services.AddScoped<ICandidateInvitationRepository, CandidateInvitationRepository>();
            services.AddScoped<ICandidateRepository, CandidateRepository>();
            services.AddScoped<ICandidateReadRepository, CandidateReadRepository>();
            services.AddScoped<ICandidateDocumentRepository, CandidateDocumentRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IDepartmentReadRepository, DepartmentReadRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeReadRepository, EmployeeReadRepository>();
            services.AddScoped<IVacancyRepository, VacancyRepository>();
            services.AddScoped<IVacancyReadRepository, VacancyReadRepository>();
            services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
            services.AddScoped<IJobApplicationReadRepository, JobApplicationReadRepository>();
            services.AddScoped<IApplicationSourceRepository, ApplicationSourceRepository>();
            services.AddScoped<ICandidateMentorReadRepository, CandidateMentorReadRepository>();
            services.AddScoped<IChatThreadRepository, ChatThreadRepository>();
            services.AddScoped<IChatReadRepository, ChatReadRepository>();
            services.AddScoped<IChatAttachmentRepository, ChatAttachmentRepository>();
            services.AddScoped<IIdentitySecrets, IdentitySecrets>();
            services.AddScoped<IInvitationSender, MailpitInvitationSender>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddSingleton( new JwtSettings(
                issuer,
                audience,
                new SymmetricSecurityKey( Encoding.UTF8.GetBytes( secret ) )
            ) );

            return services;
        }
    }
}