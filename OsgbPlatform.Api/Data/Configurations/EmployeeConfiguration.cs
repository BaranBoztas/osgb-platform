using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.FullName).HasMaxLength(200).IsRequired();

            builder.Property(e => e.Title).HasMaxLength(100).IsRequired();
        }
    }
}
