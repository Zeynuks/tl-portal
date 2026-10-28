using Application.CQRSInterfaces;

namespace Application.UseCases.Departments.Queries.GetDepartment
{
    internal sealed class GetDepartmentQueryHandler( IDepartmentReadRepository repository )
        : IQueryHandlerWithResult<GetDepartmentQuery, DepartmentResult>
    {
        public async Task<OperationResult<DepartmentResult>> HandleAsync( GetDepartmentQuery query )
        {
            DepartmentResult? department = await repository.GetByIdAsync( query.Id );

            return department is null
                ? OperationResult<DepartmentResult>.Failure( OperationError.NotFound )
                : OperationResult<DepartmentResult>.Success( department );
        }
    }
}