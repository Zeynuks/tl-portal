using Application.CQRSInterfaces;
using Application.Interfaces;

namespace Application.UseCases.Employees.Queries.GetEmployee
{
    internal sealed class GetEmployeeQueryHandler( IEmployeeStore store )
        : IQueryHandlerWithResult<GetEmployeeQuery, EmployeeResult>
    {
        public async Task<OperationResult<EmployeeResult>> HandleAsync( GetEmployeeQuery query )
        {
            EmployeeResult? employee = await store.GetAsync( query.Id );

            return employee is null
                ? OperationResult<EmployeeResult>.Failure( OperationError.NotFound )
                : OperationResult<EmployeeResult>.Success( employee );
        }
    }
}