using Microsoft.AspNetCore.Identity;

namespace OsgbPlatform.Api.Auth
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = "";

        public UserRole Role { get; set; }
    }
}
