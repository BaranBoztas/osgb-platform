using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class ValidationErrorTests
{
    private readonly HttpClient _client;

    public ValidationErrorTests(ApiFactory factory)
    {
        _client = factory.CreateClient(UserRole.Manager);
    }

    // Raw JSON: these bodies cannot be written with the request types.
    private Task<HttpResponseMessage> PostAsync(string path, string json) =>
        _client.PostAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));

    private static async Task<IDictionary<string, string[]>> ReadErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        return problem!.Errors;
    }

    [Fact]
    public async Task Login_EmptyFields_KeysAreJsonNames()
    {
        var response = await PostAsync("/api/v1/auth/login", """{ "email": "", "password": "" }""");

        var errors = await ReadErrorsAsync(response);
        Assert.Equal(["email", "password"], errors.Keys.Order());
    }

    [Theory]
    [InlineData("""{ "taxNumber": "1000000010", "hazardClass": "LowHazard", "employeeCount": 10 }""", "name")]
    [InlineData("""{ "name": "Sample Ltd.", "taxNumber": "123", "hazardClass": "LowHazard", "employeeCount": 10 }""", "taxNumber")]
    [InlineData("""{ "name": "Sample Ltd.", "taxNumber": "1000000010", "hazardClass": "Unknown", "employeeCount": 10 }""", "hazardClass")]
    [InlineData("""{ "name": "Sample Ltd.", "taxNumber": "1000000010", "hazardClass": "LowHazard", "employeeCount": "10" }""", "employeeCount")]
    public async Task CreateCustomer_InvalidField_KeyIsJsonName(string json, string expectedKey)
    {
        var response = await PostAsync("/api/v1/customers", json);

        var errors = await ReadErrorsAsync(response);
        Assert.Contains(expectedKey, errors.Keys);
        Assert.NotEmpty(errors[expectedKey]);
        Assert.DoesNotContain(errors.Keys, key => key.StartsWith("$.") || char.IsUpper(key[0]));
    }

    [Fact]
    public async Task ListEmployees_InvalidPageSize_KeyIsQueryName()
    {
        var response = await _client.GetAsync("/api/v1/employees?pageSize=0");

        var errors = await ReadErrorsAsync(response);
        Assert.Equal(["pageSize"], errors.Keys);
    }
}
