using System.Linq.Expressions;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Application.Mapping
{
    public static class CustomerMappings
    {
        public static readonly Expression<Func<Customer, CustomerResponse>> Projection = c =>
            new CustomerResponse(c.Id, c.Name, c.TaxNumber, c.HazardClass, c.EmployeeCount);

        // Declared after Projection: static fields are initialized in order.
        private static readonly Func<Customer, CustomerResponse> Compiled = Projection.Compile();

        public static CustomerResponse ToResponse(this Customer customer) => Compiled(customer);

        public static Customer ToEntity(this CreateCustomerRequest request) =>
            new Customer
            {
                Name = request.Name,
                TaxNumber = request.TaxNumber,
                HazardClass = request.HazardClass,
                EmployeeCount = request.EmployeeCount
            };
    }
}
