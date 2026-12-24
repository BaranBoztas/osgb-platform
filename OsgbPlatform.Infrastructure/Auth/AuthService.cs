using Microsoft.AspNetCore.Identity;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;

namespace OsgbPlatform.Infrastructure.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly JwtTokenService _tokenService;

        public AuthService(UserManager<AppUser> userManager, JwtTokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return null;
            }

            // Checked before the password, so a locked account rejects even the right password.
            if (await _userManager.IsLockedOutAsync(user))
            {
                return null;
            }

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                // Locks the account once the failure count reaches the configured limit.
                await _userManager.AccessFailedAsync(user);
                return null;
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var (token, expiresAt) = _tokenService.CreateToken(user);
            return new LoginResponse(token, expiresAt);
        }
    }
}
