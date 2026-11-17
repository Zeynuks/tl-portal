using Application.CQRSInterfaces;

namespace Application.UseCases.Departments.Queries.ListDepartments
{
    internal sealed class ListDepartmentsQueryHandler( IDepartmentReadRepository departmentReadRepository )
        : IQueryHandlerWithResult<ListDepartmentsQuery, IReadOnlyList<DepartmentResult>>
    {
        public async Task<OperationResult<IReadOnlyList<DepartmentResult>>> HandleAsync( ListDepartmentsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<DepartmentResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<DepartmentResult> departments =
                await departmentReadRepository.ListAsync( query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<DepartmentResult>>.Success( departments );
        }
    }
}