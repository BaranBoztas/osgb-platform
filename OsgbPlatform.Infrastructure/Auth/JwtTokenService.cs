using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace OsgbPlatform.Infrastructure.Auth
{
    public class JwtTokenService
    {
        private readonly JwtOptions _options;
        private readonly JsonWebTokenHandler _handler = new();

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public (string Token, DateTimeOffset ExpiresAt) CreateToken(AppUser user)
        {
            // System clock, not TimeProvider: JwtBearer validates lifetime against the system clock,
            // so tokens issued with the tests' fixed clock would expire as real time passes.
            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(_options.LifetimeMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                IssuedAt = now,
                NotBefore = now,
                Expires = expires,
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                    new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                    new Claim(AuthClaims.Role, user.Role.ToString())
                ]),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
                    SecurityAlgorithms.HmacSha256)
            };

            return (_handler.CreateToken(descriptor), new DateTimeOffset(expires, TimeSpan.Zero));
        }
    }
}
