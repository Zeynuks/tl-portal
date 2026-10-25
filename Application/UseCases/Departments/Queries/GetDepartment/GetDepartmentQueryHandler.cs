using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Queries.GetDepartment
{
    internal sealed class GetDepartmentQueryHandler( IDepartmentStore store )
        : IQueryHandlerWithResult<GetDepartmentQuery, DepartmentResult>
    {
        public async Task<OperationResult<DepartmentResult>> HandleAsync( GetDepartmentQuery query )
        {
            Department? department = await store.FindAsync( query.Id );
            if ( department is null )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.NotFound );
            }

            return OperationResult<DepartmentResult>.Success(
                new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId )
            );
        }
    }
}