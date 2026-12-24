using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Services
{
    public interface IAuthService
    {
        // Null for an unknown email, a wrong password and a locked-out account alike.
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
