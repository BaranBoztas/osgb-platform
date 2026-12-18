using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Models;

namespace OsgbPlatform.Api.Data
{
    public class OsgbDbContext : DbContext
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
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OsgbDbContext).Assembly);
        }
    }
}
