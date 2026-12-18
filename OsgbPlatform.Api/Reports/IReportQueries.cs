using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Reports
{
    public interface IReportQueries
    {
        // Active contracts and customers per employee, ranked by contract count.
        Task<IReadOnlyList<ProfessionalWorkloadResponse>> GetProfessionalWorkloadAsync(CancellationToken cancellationToken);
    }
}
