using Application.UseCases.Departments;
using Application.UseCases.Employees;
using Application.UseCases.Vacancies;
using Contracts.DepartmentDtos;
using Contracts.EmployeeDtos;
using Contracts.VacancyDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class VacancyMapper
    {
        public partial VacancyDetails ToDetails( VacancyRequest request );

        public partial VacancyDto ToDto( VacancyResult vacancy );

        public partial PipelineStageDto ToDto( PipelineStageResult stage );

        public partial VacancyRecruiterDto ToDto( VacancyRecruiterResult recruiter );

        public partial DepartmentOptionDto ToDto( DepartmentOptionResult result );

        public partial EmployeeOptionDto ToDto( EmployeeOptionResult result );
    }
}