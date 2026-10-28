using Application;
using Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Foundation.Database.Seeding
{
    public static class DefaultAdminSeeder
    {
        public static async Task SeedAsync( IServiceProvider services, IConfiguration configuration )
        {
            string? email = configuration[ "DevelopmentAdmin:Email" ];
            string? password = configuration[ "DevelopmentAdmin:Password" ];
            if ( string.IsNullOrWhiteSpace( email ) && string.IsNullOrWhiteSpace( password ) )
            {
                return;
            }

            if ( !EmailAddress.TryCreate( email, out EmailAddress? address ) ||
                 !AccountPassword.TryCreate( password, out AccountPassword? validPassword ) )
            {
                throw new InvalidOperationException(
                    "Configure a development admin email and a password of 12–128 characters."
                );
            }

            await using AsyncServiceScope scope = services.CreateAsyncScope();
            TlPortalDbContext context = scope.ServiceProvider.GetRequiredService<TlPortalDbContext>();
            IPasswordHasher<User> passwords = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            if ( await context.Accounts.IgnoreQueryFilters().AnyAsync( account => account.Email == address ) )
            {
                return;
            }

            User user = User.Create( address );
            Guid adminRoleId = await context.Roles.Where( role => role.Code == RoleName.Admin )
                .Select( role => role.Id )
                .SingleAsync();
            user.AssignRole( adminRoleId );
            user.Activate( passwords.HashPassword( user, validPassword.Value ), DateTime.UtcNow );
            context.Accounts.Add( user );
            await unitOfWork.CommitAsync();
        }
    }
}