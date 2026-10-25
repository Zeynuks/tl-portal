using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Queries.ListDepartments
{
    internal sealed class ListDepartmentsQueryHandler( IDepartmentStore store )
        : IQueryHandlerWithResult<ListDepartmentsQuery, IReadOnlyList<DepartmentResult>>
    {
        public async Task<OperationResult<IReadOnlyList<DepartmentResult>>> HandleAsync( ListDepartmentsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<DepartmentResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<Department> departments = await store.ListAsync( query.Offset, query.Limit );
            DepartmentResult[] results = departments
                .Select( department => new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId ) )
                .ToArray();

            return OperationResult<IReadOnlyList<DepartmentResult>>.Success( results );
        }
    }
}