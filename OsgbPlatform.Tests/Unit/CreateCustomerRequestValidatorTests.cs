using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Validators;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Tests.Unit;

public class CreateCustomerRequestValidatorTests
{
    private readonly CreateCustomerRequestValidator _validator = new();

    private static CreateCustomerRequest ValidRequest() =>
        new("Sample Textile Ltd.", "1234567890", HazardClass.Hazardous, 25);

    [Fact]
    public void ValidRequest_Passes()
    {
        var result = _validator.Validate(ValidRequest());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ZeroEmployeeCount_Fails()
    {
        var result = _validator.Validate(ValidRequest() with { EmployeeCount = 0 });

        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(CreateCustomerRequest.EmployeeCount), error.PropertyName);
    }

    [Theory]
    [InlineData("123456789")]
    [InlineData("12345678AB")]
    public void InvalidTaxNumber_Fails(string taxNumber)
    {
        var result = _validator.Validate(ValidRequest() with { TaxNumber = taxNumber });

        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(CreateCustomerRequest.TaxNumber), error.PropertyName);
    }
}
