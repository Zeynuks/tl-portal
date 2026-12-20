using Application.CQRSInterfaces;

namespace Application.UseCases.Departments.Queries.ListVacancyDepartments
{
    internal sealed class ListVacancyDepartmentsQueryHandler(
        IDepartmentReadRepository departmentReadRepository
    )
        : IQueryHandlerWithResult<ListVacancyDepartmentsQuery, DepartmentOptionResult[]>
    {
        public async Task<OperationResult<DepartmentOptionResult[]>> HandleAsync( ListVacancyDepartmentsQuery query )
        {
            DepartmentOptionResult[] result = await departmentReadRepository.ListOptionsAsync();

            return OperationResult<DepartmentOptionResult[]>.Success( result );
        }
    }
}