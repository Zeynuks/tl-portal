using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal static class ActiveEmployees
    {
        public static IQueryable<EmployeeProfile> WithRole( TlPortalDbContext db, RoleName roleName )
        {
            return
                from employee in db.EmployeeProfiles
                join account in db.Accounts on employee.AccountId equals account.Id
                join assignment in db.AccountRoles on account.Id equals assignment.AccountId
                join role in db.Roles on assignment.RoleId equals role.Id
                where account.Status == UserStatus.Active && role.Code == roleName
                select employee;
        }
    }
}