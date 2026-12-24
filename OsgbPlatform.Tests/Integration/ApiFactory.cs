using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Domain.Enums;
using OsgbPlatform.Infrastructure.Auth;
using OsgbPlatform.Infrastructure.Data;
using Testcontainers.MsSql;

namespace OsgbPlatform.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public static readonly DateOnly Today = new(2026, 12, 22);

    // Same enum format as the API (names only).
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    private static int _taxNumberCounter;

    private readonly MsSqlContainer _database = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();

    public string ConnectionString { get; private set; } = "";

    // New for every run, so no signing key is stored in the repository.
    public string JwtKey { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public async Task InitializeAsync()
    {
        await _database.StartAsync();

        ConnectionString = new SqlConnectionStringBuilder(_database.GetConnectionString())
        {
            InitialCatalog = "OsgbPlatformTests"
        }.ConnectionString;

        // Through the app's DbContext registration, so the seeding configured there runs too.
        await WithDbAsync(db => db.Database.MigrateAsync());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Program.cs reads the connection string before Build(), so ConfigureAppConfiguration would be too late.
        builder.UseSetting("ConnectionStrings:Osgb", ConnectionString);
        builder.UseSetting("Jwt:Key", JwtKey);

        // Not Development: the developer's user secrets and the demo user setup stay out of the tests.
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new FixedTimeProvider());
        });
    }

    public async Task WithDbAsync(Func<OsgbDbContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<OsgbDbContext>());
    }

    public async Task<T> WithDbAsync<T>(Func<OsgbDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<OsgbDbContext>());
    }

    // The token comes from the app's own service; the user is not stored in the database.
    public HttpClient CreateClient(UserRole role)
    {
        var user = new AppUser { Id = 1, Email = "test@osgb.example", FullName = "Test User", Role = role };
        var (token, _) = Services.GetRequiredService<JwtTokenService>().CreateToken(user);

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    // Returns the email and a random password that meets the password rules.
    public async Task<(string Email, string Password)> CreateUserAsync(UserRole role)
    {
        var email = $"user-{Guid.NewGuid():N}@osgb.example";
        var password = $"Aa1!{Convert.ToHexString(RandomNumberGenerator.GetBytes(12))}";

        await using var scope = Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var result = await userManager.CreateAsync(
            new AppUser { UserName = email, Email = email, FullName = "Test User", Role = role },
            password);

        Assert.True(result.Succeeded, string.Join(" ", result.Errors.Select(e => e.Description)));
        return (email, password);
    }

    public static string NewTaxNumber() => $"9{Interlocked.Increment(ref _taxNumberCounter):D9}";

    public async Task<int> CreateContractAsync(HazardClass hazardClass)
    {
        var contract = new Contract
        {
            Customer = new Customer
            {
                Name = "Test Customer",
                TaxNumber = NewTaxNumber(),
                HazardClass = hazardClass,
                EmployeeCount = 10
            },
            StartDate = Today.AddMonths(-1),
            MonthlyFee = 5000m,
            Status = ContractStatus.Active
        };
        await WithDbAsync(db =>
        {
            db.Contracts.Add(contract);
            return db.SaveChangesAsync();
        });
        return contract.Id;
    }

    public async Task<int> CreateEmployeeAsync(bool isActive, CertificateType type, CertificateClass? certificateClass, DateOnly validUntil)
    {
        var employee = new Employee
        {
            FullName = "Test Employee",
            Title = "Test",
            IsActive = isActive,
            Certificates =
            [
                new Certificate
                {
                    Type = type,
                    Class = certificateClass,
                    DocumentNumber = $"T-{Guid.NewGuid():N}",
                    ValidUntil = validUntil
                }
            ]
        };
        await WithDbAsync(db =>
        {
            db.Employees.Add(employee);
            return db.SaveChangesAsync();
        });
        return employee.Id;
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(Today, new TimeOnly(12, 0), TimeSpan.Zero);

        // AssignmentService uses local time; keep "today" independent of the machine's time zone.
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}

[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "Api";
}
