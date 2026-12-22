using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Auth;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Data
{
    // User tables only: one role per user is a column on AppUser, so no role tables.
    public class OsgbDbContext : IdentityUserContext<AppUser, int>
    {
        public OsgbDbContext(DbContextOptions<OsgbDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<Assignment> Assignments => Set<Assignment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity's table mapping first, so the configurations below can refine it.
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OsgbDbContext).Assembly);
        }
    }
}
