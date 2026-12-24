using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Services
{
    public interface ICertificateService
    {
        // null = no such employee; empty list = no certificates.
        Task<List<CertificateResponse>?> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken);

        Task<CertificateResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<CertificateResponse?> CreateAsync(int employeeId, CreateCertificateRequest request, CancellationToken cancellationToken);

        Task<bool> UpdateValidUntilAsync(int id, DateOnly validUntil, CancellationToken cancellationToken);

        Task<IReadOnlyList<ExpiringCertificateResponse>> GetExpiringAsync(int withinDays, CancellationToken cancellationToken);
    }
}
