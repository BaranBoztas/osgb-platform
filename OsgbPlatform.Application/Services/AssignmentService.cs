using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Exceptions;
using OsgbPlatform.Application.Mapping;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Domain.Enums;
using OsgbPlatform.Domain.Rules;

namespace OsgbPlatform.Application.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IOsgbDbContext _db;

        private readonly TimeProvider _timeProvider;

        public AssignmentService(IOsgbDbContext db, TimeProvider timeProvider)
        {
            _db = db;
            _timeProvider = timeProvider;
        }

        public async Task<AssignmentResponse?> CreateAsync(int contractId, CreateAssignmentRequest request, CancellationToken cancellationToken)
        {
            // Nullable so that "no contract" differs from a default enum value.
            var hazardClass = await _db.Contracts
                .Where(c => c.Id == contractId)
                .Select(c => (HazardClass?)c.Customer.HazardClass)
                .FirstOrDefaultAsync(cancellationToken);

            if (hazardClass is null)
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

            var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
            var requiredType = request.Role.RequiredCertificateType();

            var validClasses = await _db.Certificates
                .AsNoTracking()
                .Where(c => c.EmployeeId == employee.Id && c.Type == requiredType && c.ValidUntil >= today)
                .Select(c => c.Class)
                .ToListAsync(cancellationToken);

            if (validClasses.Count == 0)
            {
                throw new UnprocessableEntityException($"Employee {request.EmployeeId} has no valid {requiredType} certificate.");
            }

            // A specialist certificate without a class does not qualify.
            if (request.Role == AssignmentRole.SafetySpecialist
                && !validClasses.Any(c => c is not null && c.Value.CanServe(hazardClass.Value)))
            {
                throw new UnprocessableEntityException($"Employee {request.EmployeeId} has no safety specialist certificate valid for {hazardClass} workplaces.");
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
