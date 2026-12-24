using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Exceptions;
using OsgbPlatform.Application.Mapping;

namespace OsgbPlatform.Application.Services
{
    public class ContractService : IContractService
    {
        private readonly IOsgbDbContext _db;

        public ContractService(IOsgbDbContext db)
        {
            _db = db;
        }

        public async Task<ContractResponse?> CreateAsync(int customerId, CreateContractRequest request, CancellationToken cancellationToken)
        {
            if (!await _db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
            {
                return null;
            }

            var contract = request.ToEntity(customerId);
            _db.Contracts.Add(contract);
            await _db.SaveChangesAsync(cancellationToken);

            return contract.ToResponse();
        }

        public async Task<List<ContractResponse>?> GetByCustomerAsync(int customerId, CancellationToken cancellationToken)
        {
            if (!await _db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
            {
                return null;
            }

            return await _db.Contracts
                .AsNoTracking()
                .Where(c => c.CustomerId == customerId)
                .OrderBy(c => c.StartDate)
                .ThenBy(c => c.Id)
                .Select(ContractMappings.Projection)
                .ToListAsync(cancellationToken);
        }

        public Task<ContractDetailResponse?> GetDetailAsync(int id, CancellationToken cancellationToken)
        {
            return _db.Contracts
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(ContractMappings.DetailProjection)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, UpdateContractRequest request, CancellationToken cancellationToken)
        {
            var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (contract is null)
            {
                return false;
            }

            // StartDate is stored, not in the body -> 422; also avoids a 500 from CK_Contracts_EndDate.
            if (request.EndDate is not null && request.EndDate <= contract.StartDate)
            {
                throw new UnprocessableEntityException(
                    $"End date must be after the contract's start date ({contract.StartDate:yyyy-MM-dd}).");
            }

            // Compare against the version the client read, not the one just loaded.
            var entry = _db.Entry(contract);
            entry.Property(c => c.RowVersion).OriginalValue = request.Version!;

            contract.MonthlyFee = request.MonthlyFee;
            contract.EndDate = request.EndDate;

            // Marked as modified so the UPDATE and its version check run even when the values are unchanged.
            entry.Property(c => c.MonthlyFee).IsModified = true;
            entry.Property(c => c.EndDate).IsModified = true;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            // 0 rows affected: the version changed after the client read it.
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException(
                    $"Contract {id} was changed by someone else after you read it. Reload it and try again.");
            }

            return true;
        }
    }
}
