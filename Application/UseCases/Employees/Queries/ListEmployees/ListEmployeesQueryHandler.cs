using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Queries.ListEmployees
{
    internal sealed class ListEmployeesQueryHandler( IEmployeeReadRepository repository )
        : IQueryHandlerWithResult<ListEmployeesQuery, IReadOnlyList<EmployeeResult>>
    {
        public async Task<OperationResult<IReadOnlyList<EmployeeResult>>> HandleAsync( ListEmployeesQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<EmployeeResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<EmployeeResult> employees = await repository.ListAsync( query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<EmployeeResult>>.Success( employees );
        }
    }
}