using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.ArchiveDepartment
{
    internal sealed class ArchiveDepartmentCommandHandler( IDepartmentStore store, IIdentityStore identity, TimeProvider timeProvider )
        : ICommandHandlerWithResult<ArchiveDepartmentCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchiveDepartmentCommand command )
        {
            return identity.InTransactionAsync( async () =>
            {
                Department? department = await store.FindAsync( command.Id );
                if ( department is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                bool hasEmployeesOrVacancies = await store.HasEmployeesOrVacanciesAsync( department.Id );
                if ( department.Archive( hasEmployeesOrVacancies, timeProvider.GetUtcNow().UtcDateTime ).IsFailure ||
                     !await store.SaveAsync() )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}