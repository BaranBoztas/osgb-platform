using OsgbPlatform.Application.Auth;

namespace OsgbPlatform.Application.Dtos
{
    public record CurrentUserResponse(int Id, string Email, string FullName, UserRole Role);
}
