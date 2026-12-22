using Domain.Identity;

namespace Application.UseCases.Identity
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync( Guid id );
        Task<User?> GetByEmailAsync( EmailAddress email );
        Task<bool> EmailExistsAsync( EmailAddress email );
        Task<bool> HasRoleAsync( Guid accountId, RoleName role );
        Task<User?> GetByIdWithRolesAsync( Guid id );
        Task<bool> HasOtherActiveAdminAsync( Guid accountId, Guid adminRoleId );
        void Add( User account );

        Task<CurrentAccountResult?> GetCurrentAccountAsync( Guid accountId );
    }
}