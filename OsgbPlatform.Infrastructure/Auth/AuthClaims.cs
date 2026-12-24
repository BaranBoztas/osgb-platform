using Microsoft.IdentityModel.JsonWebTokens;

namespace OsgbPlatform.Infrastructure.Auth
{
    // Claim names as they appear in the token; inbound claim mapping is off.
    public static class AuthClaims
    {
        public const string UserId = JwtRegisteredClaimNames.Sub;
        public const string Email = JwtRegisteredClaimNames.Email;
        public const string Name = JwtRegisteredClaimNames.Name;
        public const string Role = "role";
    }
}
