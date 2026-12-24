using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Infrastructure.Data.Configurations
{
    // Same limits as CreateContractRequestValidator.
    public class ContractConfiguration : IEntityTypeConfiguration<Contract>
    {
        public void Configure(EntityTypeBuilder<Contract> builder)
        {
            // EndDate is nullable (open-ended contract), so NULL must pass the check.
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Contracts_MonthlyFee", "[MonthlyFee] > 0");
                t.HasCheckConstraint("CK_Contracts_EndDate", "[EndDate] IS NULL OR [EndDate] > [StartDate]");
            });

            // Exactly two decimals; explicit precision avoids EF's truncation warning.
            builder.Property(c => c.MonthlyFee).HasPrecision(12, 2);

            builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

            // For the professional workload report (Status = 'Active').
            builder.HasIndex(c => c.Status);

            // Optimistic concurrency: a stale RowVersion updates 0 rows -> DbUpdateConcurrencyException.
            builder.Property(c => c.RowVersion).IsRowVersion();

            builder.HasOne(c => c.Customer)
                .WithMany(c => c.Contracts)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
