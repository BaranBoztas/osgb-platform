using System.Linq.Expressions;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Mapping
{
    public static class ContractMappings
    {
        public static readonly Expression<Func<Contract, ContractResponse>> Projection = c =>
            new ContractResponse(c.Id, c.CustomerId, c.StartDate, c.EndDate, c.MonthlyFee, c.Status, c.ApprovedOn, c.RowVersion);

        // Nested projection instead of Include: only the needed columns are read.
        public static readonly Expression<Func<Contract, ContractDetailResponse>> DetailProjection = c =>
            new ContractDetailResponse(
                c.Id,
                c.CustomerId,
                c.Customer.Name,
                c.StartDate,
                c.EndDate,
                c.MonthlyFee,
                c.Status,
                c.ApprovedOn,
                c.RowVersion,
                c.Assignments.AsQueryable().OrderBy(a => a.Id).Select(AssignmentMappings.Projection).ToList());

        private static readonly Func<Contract, ContractResponse> Compiled = Projection.Compile();

        public static ContractResponse ToResponse(this Contract contract) => Compiled(contract);

        public static Contract ToEntity(this CreateContractRequest request, int customerId) =>
            new Contract
            {
                CustomerId = customerId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                MonthlyFee = request.MonthlyFee,
                Status = ContractStatus.Draft
            };
    }
}
