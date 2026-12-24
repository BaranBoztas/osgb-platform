namespace OsgbPlatform.Infrastructure.Auth
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        // HMAC-SHA256 needs a key of at least 256 bits.
        public const int MinimumKeyBytes = 32;

        public string Issuer { get; set; } = "";

        public string Audience { get; set; } = "";

        public string Key { get; set; } = "";

        public int LifetimeMinutes { get; set; }
    }
}
