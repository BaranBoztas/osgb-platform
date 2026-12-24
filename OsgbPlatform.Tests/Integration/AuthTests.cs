using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class AuthTests
{
    // Same values as appsettings.json.
    private const string Issuer = "OsgbPlatform";
    private const string Audience = "OsgbPlatform";

    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public AuthTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, password), ApiFactory.Json);

    private Task<HttpResponseMessage> GetMeAsync(string? token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return _client.SendAsync(request);
    }

    private static string CreateToken(byte[] key, DateTime expires) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            IssuedAt = expires.AddHours(-1),
            NotBefore = expires.AddHours(-1),
            Expires = expires,
            Subject = new ClaimsIdentity(
            [
                new Claim(AuthClaims.UserId, "1"),
                new Claim(AuthClaims.Email, "someone@osgb.example"),
                new Claim(AuthClaims.Name, "Someone"),
                new Claim(AuthClaims.Role, nameof(UserRole.Manager))
            ]),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        });

    [Theory]
    [InlineData(UserRole.Manager)]
    [InlineData(UserRole.Staff)]
    public async Task Login_ValidCredentials_ReturnsTokenForMe(UserRole role)
    {
        var (email, password) = await _factory.CreateUserAsync(role);

        var login = await LoginAsync(email, password);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>(ApiFactory.Json);
        Assert.False(string.IsNullOrEmpty(body!.AccessToken));
        Assert.True(body.ExpiresAt > DateTimeOffset.UtcNow);

        var me = await GetMeAsync(body.AccessToken);

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var user = await me.Content.ReadFromJsonAsync<CurrentUserResponse>(ApiFactory.Json);
        Assert.Equal(email, user!.Email);
        Assert.Equal(role, user.Role);
    }

    [Fact]
    public async Task Login_WrongPasswordAndUnknownEmail_SameUnauthorizedResponse()
    {
        var (email, _) = await _factory.CreateUserAsync(UserRole.Staff);

        var wrongPassword = await LoginAsync(email, "Wrong-Password-1");
        var unknownEmail = await LoginAsync($"missing-{Guid.NewGuid():N}@osgb.example", "Wrong-Password-1");

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        var first = await wrongPassword.Content.ReadFromJsonAsync<ProblemDetails>();
        var second = await unknownEmail.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.False(string.IsNullOrEmpty(first!.Detail));
        Assert.Equal(first.Detail, second!.Detail);
    }

    [Fact]
    public async Task Login_AfterFiveFailures_RejectsCorrectPassword()
    {
        var (email, password) = await _factory.CreateUserAsync(UserRole.Staff);

        for (var i = 0; i < 5; i++)
        {
            await LoginAsync(email, "Wrong-Password-1");
        }

        var response = await LoginAsync(email, password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_MissingFields_Returns400()
    {
        var response = await LoginAsync("", "");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithoutToken_Returns401()
    {
        var response = await GetMeAsync(null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_ExpiredToken_Returns401()
    {
        // Past the 30-second clock skew.
        var token = CreateToken(Encoding.UTF8.GetBytes(_factory.JwtKey), DateTime.UtcNow.AddMinutes(-5));

        var response = await GetMeAsync(token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_TokenSignedWithOtherKey_Returns401()
    {
        var token = CreateToken(RandomNumberGenerator.GetBytes(48), DateTime.UtcNow.AddMinutes(30));

        var response = await GetMeAsync(token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
