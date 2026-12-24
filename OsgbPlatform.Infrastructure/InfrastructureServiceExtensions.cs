using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OsgbPlatform.Application.Data;
using OsgbPlatform.Application.Reports;
using OsgbPlatform.Application.Services;
using OsgbPlatform.Infrastructure.Auth;
using OsgbPlatform.Infrastructure.Data;
using OsgbPlatform.Infrastructure.Reports;

namespace OsgbPlatform.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Fail at startup if the connection string is missing, not at the first request.
            var connectionString = configuration.GetConnectionString("Osgb")
                ?? throw new InvalidOperationException("Connection string 'Osgb' is not configured (see README, Getting started).");

            // Migrations are not applied at startup.
            services.AddDbContext<OsgbDbContext>(options => options
                .UseSqlServer(connectionString)
                .UseSeeding((context, _) => SeedData.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => SeedData.SeedAsync(context, cancellationToken)));

            // Same instance per request as OsgbDbContext, not a second context.
            services.AddScoped<IOsgbDbContext>(sp => sp.GetRequiredService<OsgbDbContext>());

            services.AddScoped<IReportQueries, ReportQueries>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddIdentityCore<AppUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 10;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<OsgbDbContext>();

            // Fail at startup with a readable message if the key is missing or too short.
            services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
            services.AddOptions<JwtOptions>()
                .BindConfiguration(JwtOptions.SectionName)
                .ValidateOnStart();
            services.AddSingleton<JwtTokenService>();

            return services;
        }
    }
}
