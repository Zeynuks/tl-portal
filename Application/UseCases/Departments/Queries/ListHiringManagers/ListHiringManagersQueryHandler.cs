using Application.CQRSInterfaces;
using Application.UseCases.Employees;

namespace Application.UseCases.Departments.Queries.ListHiringManagers
{
    internal sealed class ListHiringManagersQueryHandler(
        IDepartmentReadRepository departmentReadRepository
    )
        : IQueryHandlerWithResult<ListHiringManagersQuery, EmployeeOptionResult[]>
    {
        public async Task<OperationResult<EmployeeOptionResult[]>> HandleAsync( ListHiringManagersQuery query )
        {
            EmployeeOptionResult[]? result =
                await departmentReadRepository.ListHiringManagersAsync( query.DepartmentId );

            return result is null
                ? OperationResult<EmployeeOptionResult[]>.Failure( OperationError.NotFound )
                : OperationResult<EmployeeOptionResult[]>.Success( result );
        }
    }
}