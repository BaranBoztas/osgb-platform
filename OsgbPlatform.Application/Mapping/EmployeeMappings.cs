using System.Linq.Expressions;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Application.Mapping
{
    public static class EmployeeMappings
    {
        public static readonly Expression<Func<Employee, EmployeeResponse>> Projection = e =>
            new EmployeeResponse(e.Id, e.FullName, e.Title, e.IsActive);

        private static readonly Func<Employee, EmployeeResponse> Compiled = Projection.Compile();

        public static EmployeeResponse ToResponse(this Employee employee) => Compiled(employee);
    }
}
