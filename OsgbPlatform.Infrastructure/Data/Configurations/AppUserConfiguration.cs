using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Infrastructure.Data.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u => u.FullName).HasMaxLength(200).IsRequired();

            // Stored as the name: readable in SQL, safe from enum renumbering.
            builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        }
    }
}
