namespace Application.UseCases.Employees
{
    public interface IEmployeeReadRepository
    {
        Task<IReadOnlyList<EmployeeResult>> ListAsync( int offset, int limit );
        Task<EmployeeResult?> GetByIdAsync( Guid id );
    }
}