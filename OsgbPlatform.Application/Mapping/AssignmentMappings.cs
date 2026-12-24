using System.Linq.Expressions;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Application.Mapping
{
    public static class AssignmentMappings
    {
        public static readonly Expression<Func<Assignment, AssignmentResponse>> Projection = a =>
            new AssignmentResponse(a.Id, a.ContractId, a.EmployeeId, a.Employee.FullName, a.Role);

        // a.Employee must be loaded, or this throws.
        private static readonly Func<Assignment, AssignmentResponse> Compiled = Projection.Compile();

        public static AssignmentResponse ToResponse(this Assignment assignment) => Compiled(assignment);

        public static Assignment ToEntity(this CreateAssignmentRequest request, int contractId) =>
            new Assignment
            {
                ContractId = contractId,
                EmployeeId = request.EmployeeId,
                Role = request.Role
            };
    }
}
