using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Infrastructure.Data.Configurations
{
    public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.Property(c => c.DocumentNumber).HasMaxLength(50).IsRequired();

            builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(c => c.Class).HasConversion<string>().HasMaxLength(1);

            // For the expiring certificates report: range read on ValidUntil, already sorted.
            builder.HasIndex(c => c.ValidUntil);

            builder.HasOne(c => c.Employee)
                .WithMany(e => e.Certificates)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
