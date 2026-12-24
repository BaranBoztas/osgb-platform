using Dapper;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Reports;
using OsgbPlatform.Infrastructure.Data;

namespace OsgbPlatform.Infrastructure.Reports
{
    public class ReportQueries : IReportQueries
    {
        // User input goes only into parameters; 'Active' is a fixed literal.
        // Column aliases match the DTO property names (Dapper maps by name).
        // COUNT(DISTINCT): two roles on one contract count once.
        // RANK(): ties share a rank and the next one is skipped (1, 2, 2, 4).
        private const string ProfessionalWorkloadSql = """
            WITH ActiveAssignments AS (
                SELECT a.EmployeeId, a.ContractId, c.CustomerId
                FROM Assignments AS a
                INNER JOIN Contracts AS c ON c.Id = a.ContractId
                WHERE c.Status = 'Active'
            ),
            Workload AS (
                SELECT
                    e.Id AS EmployeeId,
                    e.FullName,
                    COUNT(DISTINCT aa.ContractId) AS ContractCount,
                    COUNT(DISTINCT aa.CustomerId) AS CustomerCount
                FROM ActiveAssignments AS aa
                INNER JOIN Employees AS e ON e.Id = aa.EmployeeId
                GROUP BY e.Id, e.FullName
            )
            SELECT
                EmployeeId,
                FullName,
                ContractCount,
                CustomerCount,
                RANK() OVER (ORDER BY ContractCount DESC) AS [Rank]
            FROM Workload
            ORDER BY [Rank], FullName;
            """;

        private readonly OsgbDbContext _db;

        public ReportQueries(OsgbDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<ProfessionalWorkloadResponse>> GetProfessionalWorkloadAsync(CancellationToken cancellationToken)
        {
            var connection = _db.Database.GetDbConnection();

            var command = new CommandDefinition(ProfessionalWorkloadSql, cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync<ProfessionalWorkloadResponse>(command);
            return rows.AsList();
        }
    }
}
