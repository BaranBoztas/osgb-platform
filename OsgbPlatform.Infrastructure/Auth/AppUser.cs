using Microsoft.AspNetCore.Identity;
using OsgbPlatform.Application.Auth;

namespace OsgbPlatform.Infrastructure.Auth
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = "";

        public UserRole Role { get; set; }
    }
}
