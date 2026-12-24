using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Exceptions;
using OsgbPlatform.Application.Mapping;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IOsgbDbContext _db;

        public CustomerService(IOsgbDbContext db)
        {
            _db = db;
        }

        public Task<PagedResponse<CustomerResponse>> GetAllAsync(HazardClass? hazardClass, int page, int pageSize, CancellationToken cancellationToken)
        {
            return _db.Customers
                .AsNoTracking()
                .Where(c => hazardClass == null || c.HazardClass == hazardClass)
                .OrderBy(c => c.Id)
                .Select(CustomerMappings.Projection)
                .ToPagedResponseAsync(page, pageSize, cancellationToken);
        }

        public Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _db.Customers
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(CustomerMappings.Projection)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            // Pre-check for a readable 409; it does not close the race.
            if (await _db.Customers.AnyAsync(c => c.TaxNumber == request.TaxNumber, cancellationToken))
            {
                throw new ConflictException($"A customer with tax number {request.TaxNumber} already exists.");
            }

            var customer = request.ToEntity();
            _db.Customers.Add(customer);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            // The unique index closes the race.
            catch (DuplicateKeyException)
            {
                throw new ConflictException($"A customer with tax number {request.TaxNumber} already exists.");
            }

            return customer.ToResponse();
        }
    }
}
