using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Data;
using OsgbPlatform.Api.Dtos;
using OsgbPlatform.Api.Exceptions;
using OsgbPlatform.Api.Mapping;

namespace OsgbPlatform.Api.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly OsgbDbContext _db;

        public AssignmentService(OsgbDbContext db)
        {
            _db = db;
        }

        public async Task<AssignmentResponse?> CreateAsync(int contractId, CreateAssignmentRequest request, CancellationToken cancellationToken)
        {
            if (!await _db.Contracts.AnyAsync(c => c.Id == contractId, cancellationToken))
            {
                return null;
            }

            // The employee is in the body, not the path -> 422, not 404.
            // Tracked on purpose: the response needs assignment.Employee.
            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

            if (employee is null)
            {
                throw new UnprocessableEntityException($"Employee {request.EmployeeId} does not exist.");
            }

            if (!employee.IsActive)
            {
                throw new UnprocessableEntityException($"Employee {request.EmployeeId} is not active and cannot be assigned.");
            }

            var assignment = request.ToEntity(contractId);
            _db.Assignments.Add(assignment);
            await _db.SaveChangesAsync(cancellationToken);

            // The employee is tracked, so EF has set assignment.Employee; ToResponse reads its FullName.
            return assignment.ToResponse();
        }

        public Task<AssignmentResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _db.Assignments
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(AssignmentMappings.Projection)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
