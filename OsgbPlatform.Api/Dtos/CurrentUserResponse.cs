using OsgbPlatform.Api.Auth;

namespace OsgbPlatform.Api.Dtos
{
    public record CurrentUserResponse(int Id, string Email, string FullName, UserRole Role);
}
