using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class ContractTests
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ContractTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(UserRole.Manager);
    }

    private async Task<byte[]> GetVersionAsync(int contractId)
    {
        var contract = await _client.GetFromJsonAsync<ContractDetailResponse>($"/api/v1/contracts/{contractId}", ApiFactory.Json);
        return contract!.Version;
    }

    [Fact]
    public async Task Update_WithCurrentVersion_Returns204_ThenStaleVersion_Returns409()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.Hazardous);
        var version = await GetVersionAsync(contractId);

        var first = await _client.PatchAsJsonAsync(
            $"/api/v1/contracts/{contractId}", new UpdateContractRequest(6000m, null, version), ApiFactory.Json);
        var second = await _client.PatchAsJsonAsync(
            $"/api/v1/contracts/{contractId}", new UpdateContractRequest(7000m, null, version), ApiFactory.Json);

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

        var fee = await _factory.WithDbAsync(db =>
            db.Contracts.Where(c => c.Id == contractId).Select(c => c.MonthlyFee).SingleAsync());
        Assert.Equal(6000m, fee);
    }

    [Fact]
    public async Task Update_WithoutVersion_Returns400()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.Hazardous);

        var response = await _client.PatchAsJsonAsync(
            $"/api/v1/contracts/{contractId}", new UpdateContractRequest(6000m, null, null), ApiFactory.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_MissingContract_Returns404()
    {
        var response = await _client.PatchAsJsonAsync(
            "/api/v1/contracts/999999", new UpdateContractRequest(6000m, null, [1, 2, 3, 4, 5, 6, 7, 8]), ApiFactory.Json);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
