using System.Text;
using Microsoft.Extensions.Options;

namespace OsgbPlatform.Infrastructure.Auth
{
    // Messages never include the key itself.
    public class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            var failures = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Key))
            {
                failures.Add("Jwt:Key is not configured (see README, Getting started).");
            }
            else if (Encoding.UTF8.GetByteCount(options.Key) < JwtOptions.MinimumKeyBytes)
            {
                failures.Add($"Jwt:Key must be at least {JwtOptions.MinimumKeyBytes} bytes (see README, Getting started).");
            }

            if (string.IsNullOrWhiteSpace(options.Issuer))
            {
                failures.Add("Jwt:Issuer is not configured.");
            }

            if (string.IsNullOrWhiteSpace(options.Audience))
            {
                failures.Add("Jwt:Audience is not configured.");
            }

            if (options.LifetimeMinutes <= 0)
            {
                failures.Add("Jwt:LifetimeMinutes must be greater than 0.");
            }

            return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
        }
    }
}
