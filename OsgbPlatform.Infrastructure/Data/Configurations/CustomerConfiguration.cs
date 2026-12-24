using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Infrastructure.Data.Configurations
{
    // Same limits as CreateCustomerRequestValidator; the constraints also hold for direct SQL writes.
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint("CK_Customers_EmployeeCount", "[EmployeeCount] > 0"));

            builder.Property(c => c.Name).HasMaxLength(200).IsRequired();

            builder.Property(c => c.TaxNumber).HasMaxLength(10).IsRequired();

            // Unique even under concurrent requests; CustomerService turns the violation into 409.
            builder.HasIndex(c => c.TaxNumber).IsUnique();

            // Stored as the name: readable in SQL, safe from enum renumbering.
            builder.Property(c => c.HazardClass).HasConversion<string>().HasMaxLength(20);

            // For the ?hazardClass= filter on the customer list.
            builder.HasIndex(c => c.HazardClass);
        }
    }
}
