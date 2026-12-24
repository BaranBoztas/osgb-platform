using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Mapping;

namespace OsgbPlatform.Application.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly IOsgbDbContext _db;

        private readonly TimeProvider _timeProvider;

        public CertificateService(IOsgbDbContext db, TimeProvider timeProvider)
        {
            _db = db;
            _timeProvider = timeProvider;
        }

        public async Task<List<CertificateResponse>?> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken)
        {
            if (!await _db.Employees.AnyAsync(e => e.Id == employeeId, cancellationToken))
            {
                return null;
            }

            return await _db.Certificates
                .AsNoTracking()
                .Where(c => c.EmployeeId == employeeId)
                .OrderBy(c => c.Id)
                .Select(CertificateMappings.Projection)
                .ToListAsync(cancellationToken);
        }

        public Task<CertificateResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _db.Certificates
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(CertificateMappings.Projection)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<CertificateResponse?> CreateAsync(int employeeId, CreateCertificateRequest request, CancellationToken cancellationToken)
        {
            if (!await _db.Employees.AnyAsync(e => e.Id == employeeId, cancellationToken))
            {
                return null;
            }

            var certificate = request.ToEntity(employeeId);
            _db.Certificates.Add(certificate);
            await _db.SaveChangesAsync(cancellationToken);

            return certificate.ToResponse();
        }

        public async Task<bool> UpdateValidUntilAsync(int id, DateOnly validUntil, CancellationToken cancellationToken)
        {
            var certificate = await _db.Certificates.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (certificate is null)
            {
                return false;
            }

            certificate.ValidUntil = validUntil;
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<IReadOnlyList<ExpiringCertificateResponse>> GetExpiringAsync(int withinDays, CancellationToken cancellationToken)
        {
            // Server's local date.
            var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);

            // Limit on the column itself, so the WHERE is a plain date range.
            var limit = today.AddDays(withinDays);

            return await _db.Certificates
                .AsNoTracking()
                .Where(c => c.ValidUntil <= limit)
                .OrderBy(c => c.ValidUntil)
                .ThenBy(c => c.Id)
                .Select(c => new ExpiringCertificateResponse(
                    c.Id,
                    c.EmployeeId,
                    c.Employee.FullName,
                    c.Type,
                    c.DocumentNumber,
                    c.ValidUntil,
                    c.ValidUntil.DayNumber - today.DayNumber))
                .ToListAsync(cancellationToken);
        }
    }
}
