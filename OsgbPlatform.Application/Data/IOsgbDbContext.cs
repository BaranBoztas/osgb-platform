using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OsgbPlatform.Domain.Entities;

namespace OsgbPlatform.Application.Data
{
    // User tables are left out on purpose: only the authentication code uses them.
    public interface IOsgbDbContext
    {
        DbSet<Customer> Customers { get; }
        DbSet<Employee> Employees { get; }
        DbSet<Certificate> Certificates { get; }
        DbSet<Contract> Contracts { get; }
        DbSet<Assignment> Assignments { get; }

        EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;

        // Throws DuplicateKeyException when a unique index rejects a row.
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
