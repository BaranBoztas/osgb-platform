using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Mapping;

namespace OsgbPlatform.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IOsgbDbContext _db;

        public EmployeeService(IOsgbDbContext db)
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
