namespace OsgbPlatform.Api.Dtos
{
    public record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt);
}
