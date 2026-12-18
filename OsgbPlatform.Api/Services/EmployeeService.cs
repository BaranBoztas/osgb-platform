using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Data;
using OsgbPlatform.Api.Dtos;
using OsgbPlatform.Api.Mapping;

namespace OsgbPlatform.Api.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly OsgbDbContext _db;

        public EmployeeService(OsgbDbContext db)
        {
            _db = db;
        }

        public Task<PagedResponse<EmployeeResponse>> GetAllAsync(bool? isActive, int page, int pageSize, CancellationToken cancellationToken)
        {
            return _db.Employees
                .AsNoTracking()
                .Where(e => isActive == null || e.IsActive == isActive)
                .OrderBy(e => e.Id)
                .Select(EmployeeMappings.Projection)
                .ToPagedResponseAsync(page, pageSize, cancellationToken);
        }

        public Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _db.Employees
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(EmployeeMappings.Projection)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
