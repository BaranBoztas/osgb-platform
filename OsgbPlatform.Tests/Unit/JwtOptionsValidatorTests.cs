using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Tests.Unit;

public class JwtOptionsValidatorTests
{
    private readonly JwtOptionsValidator _validator = new();

    private static JwtOptions Options(string key) => new()
    {
        Issuer = "issuer",
        Audience = "audience",
        Key = key,
        LifetimeMinutes = 60
    };

    [Fact]
    public void MissingKey_Fails()
    {
        var result = _validator.Validate(null, Options(""));

        Assert.True(result.Failed);
    }

    [Theory]
    [InlineData("0123456789")]
    [InlineData("0123456789012345678901234567890")]
    public void ShortKey_FailsWithoutShowingTheKey(string key)
    {
        var result = _validator.Validate(null, Options(key));

        Assert.True(result.Failed);
        Assert.DoesNotContain(key, result.FailureMessage);
    }

    [Fact]
    public void KeyOf32Bytes_Passes()
    {
        var result = _validator.Validate(null, Options(new string('k', JwtOptions.MinimumKeyBytes)));

        Assert.True(result.Succeeded);
    }
}
