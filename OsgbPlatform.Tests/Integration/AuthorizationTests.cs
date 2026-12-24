using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class AuthorizationTests
{
    private readonly ApiFactory _factory;

    public AuthorizationTests(ApiFactory factory)
    {
        _factory = factory;
    }

    // Ids are from the seed data.
    public static TheoryData<string> ReadUrls =>
    [
        "/api/v1/customers",
        "/api/v1/employees",
        "/api/v1/certificates/1",
        "/api/v1/contracts/1",
        "/api/v1/assignments/1",
        "/api/v1/reports/professional-workload"
    ];

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
    }

    [Theory]
    [MemberData(nameof(ReadUrls))]
    public async Task Get_WithoutToken_Returns401(string url)
    {
        var response = await _factory.CreateClient().GetAsync(url);

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized);
        Assert.Contains(response.Headers.WwwAuthenticate, header => header.Scheme == "Bearer");
    }

    [Theory]
    [MemberData(nameof(ReadUrls))]
    public async Task Get_AsStaff_Returns200(string url)
    {
        var response = await _factory.CreateClient(UserRole.Staff).GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", "/api/v1/customers")]
    [InlineData("POST", "/api/v1/employees/1/certificates")]
    [InlineData("PATCH", "/api/v1/certificates/1")]
    [InlineData("POST", "/api/v1/customers/1/contracts")]
    [InlineData("PATCH", "/api/v1/contracts/1")]
    [InlineData("POST", "/api/v1/contracts/1/assignments")]
    public async Task Write_AsStaff_Returns403(string method, string url)
    {
        // The body is invalid on purpose: the role is checked before validation.
        var request = new HttpRequestMessage(new HttpMethod(method), url) { Content = JsonContent.Create(new { }) };

        var response = await _factory.CreateClient(UserRole.Staff).SendAsync(request);

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UnknownAddress_WithoutToken_Returns404()
    {
        var response = await _factory.CreateClient().GetAsync("/api/unknown");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
