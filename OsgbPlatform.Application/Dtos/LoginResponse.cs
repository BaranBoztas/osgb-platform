namespace OsgbPlatform.Application.Dtos
{
    public record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt);
}
