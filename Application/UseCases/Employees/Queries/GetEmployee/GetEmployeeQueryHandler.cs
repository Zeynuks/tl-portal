using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Queries.GetEmployee
{
    internal sealed class GetEmployeeQueryHandler( IEmployeeReadRepository repository )
        : IQueryHandlerWithResult<GetEmployeeQuery, EmployeeResult>
    {
        public async Task<OperationResult<EmployeeResult>> HandleAsync( GetEmployeeQuery query )
        {
            EmployeeResult? employee = await repository.GetByIdAsync( query.Id );

            return employee is null
                ? OperationResult<EmployeeResult>.Failure( OperationError.NotFound )
                : OperationResult<EmployeeResult>.Success( employee );
        }
    }
}