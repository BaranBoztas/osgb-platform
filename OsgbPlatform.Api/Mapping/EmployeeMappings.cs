using System.Linq.Expressions;
using OsgbPlatform.Api.Dtos;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Mapping
{
    public static class EmployeeMappings
    {
        public static readonly Expression<Func<Employee, EmployeeResponse>> Projection = e =>
            new EmployeeResponse(e.Id, e.FullName, e.Title, e.IsActive);

        private static readonly Func<Employee, EmployeeResponse> Compiled = Projection.Compile();

        public static EmployeeResponse ToResponse(this Employee employee) => Compiled(employee);
    }
}
