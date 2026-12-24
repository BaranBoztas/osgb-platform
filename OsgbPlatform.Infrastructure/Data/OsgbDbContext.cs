using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Exceptions;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Infrastructure.Data
{
    // User tables only: one role per user is a column on AppUser, so no role tables.
    public class OsgbDbContext : IdentityUserContext<AppUser, int>, IOsgbDbContext
    {
        public OsgbDbContext(DbContextOptions<OsgbDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<Assignment> Assignments => Set<Assignment>();

        // The other SaveChangesAsync overload calls this one.
        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            }
            // 2601 = unique index, 2627 = unique or primary key constraint.
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new DuplicateKeyException(ex);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity's table mapping first, so the configurations below can refine it.
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OsgbDbContext).Assembly);
        }
    }
}
