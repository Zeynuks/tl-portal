using System.Net.Mail;
using Contracts.Outbox;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Worker
{
    internal sealed class AdvancementEmail( TlPortalDbContext db, IConfiguration configuration )
    {
        public async Task SendAsync( SendCandidateAdvancementEmailV1 advancement,
            CancellationToken cancellationToken )
        {
            var recipient = await (
                from application in db.JobApplications
                join candidate in db.Candidates on application.CandidateId equals candidate.Id
                join account in db.Accounts on candidate.AccountId equals account.Id
                join vacancy in db.Vacancies.IgnoreQueryFilters() on application.VacancyId equals vacancy.Id
                where application.Id == advancement.ApplicationId && candidate.Id == advancement.CandidateId
                                                                  && account.Status == UserStatus.Active
                select new
                {
                    account.Email,
                    vacancy.Title
                }
            ).SingleOrDefaultAsync( cancellationToken );
            if ( recipient is null )
            {
                return;
            }

            using MailMessage message = new(
                configuration[ "Mailpit:From" ] ?? "noreply@tlportal.local",
                recipient.Email.Value,
                "Ваш отклик продвинулся на новый этап",
                $"Ваш отклик на вакансию «{recipient.Title}» перешёл на этап «{advancement.StageName}»."
            );
            using SmtpClient smtp = new(
                configuration[ "Mailpit:Host" ] ?? "127.0.0.1",
                configuration.GetValue( "Mailpit:Port", 1025 )
            );
            await smtp.SendMailAsync( message, cancellationToken );
        }
    }
}