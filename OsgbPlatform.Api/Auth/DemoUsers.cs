using Microsoft.AspNetCore.Identity;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Api.Auth
{
    // Development only: creates the demo accounts when their passwords are set in configuration.
    public static class DemoUsers
    {
        public const string ManagerEmail = "manager@osgb.example";
        public const string StaffEmail = "staff@osgb.example";

        public static async Task EnsureCreatedAsync(WebApplication app)
        {
            var managerPassword = app.Configuration["DemoUsers:ManagerPassword"];
            var staffPassword = app.Configuration["DemoUsers:StaffPassword"];

            if (string.IsNullOrEmpty(managerPassword) && string.IsNullOrEmpty(staffPassword))
            {
                return;
            }

            await using var scope = app.Services.CreateAsyncScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DemoUsers));

            if (!string.IsNullOrEmpty(managerPassword))
            {
                await EnsureUserAsync(userManager, logger, ManagerEmail, "Demo Manager", UserRole.Manager, managerPassword);
            }

            if (!string.IsNullOrEmpty(staffPassword))
            {
                await EnsureUserAsync(userManager, logger, StaffEmail, "Demo Staff", UserRole.Staff, staffPassword);
            }
        }

        private static async Task EnsureUserAsync(
            UserManager<AppUser> userManager, ILogger logger, string email, string fullName, UserRole role, string password)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
            {
                return;
            }

            var user = new AppUser { UserName = email, Email = email, FullName = fullName, Role = role };
            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                // Identity's descriptions name the broken rule, not the password.
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Demo user '{email}' could not be created: {errors}");
            }

            logger.LogInformation("Created demo user {Email}", email);
        }
    }
}
