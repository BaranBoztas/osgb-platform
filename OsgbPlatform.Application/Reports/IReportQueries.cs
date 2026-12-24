using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Reports
{
    public interface IReportQueries
    {
        // Active contracts and customers per employee, ranked by contract count.
        Task<IReadOnlyList<ProfessionalWorkloadResponse>> GetProfessionalWorkloadAsync(CancellationToken cancellationToken);
    }
}
