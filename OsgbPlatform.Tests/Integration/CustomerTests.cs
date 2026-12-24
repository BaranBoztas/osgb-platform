using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Exceptions;
using OsgbPlatform.Domain.Entities;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class CustomerTests
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public CustomerTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(UserRole.Manager);
    }

    private static CreateCustomerRequest NewRequest(string taxNumber) =>
        new("Sample Logistics Ltd.", taxNumber, HazardClass.LowHazard, 30);

    [Fact]
    public async Task Create_DuplicateTaxNumber_Returns409()
    {
        var request = NewRequest(ApiFactory.NewTaxNumber());

        var first = await _client.PostAsJsonAsync("/api/v1/customers", request, ApiFactory.Json);
        var second = await _client.PostAsJsonAsync("/api/v1/customers", request, ApiFactory.Json);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Create_SameTaxNumberConcurrently_OneCreatedOneConflict()
    {
        var taxNumber = ApiFactory.NewTaxNumber();
        var request = NewRequest(taxNumber);

        var responses = await Task.WhenAll(
            _client.PostAsJsonAsync("/api/v1/customers", request, ApiFactory.Json),
            _client.PostAsJsonAsync("/api/v1/customers", request, ApiFactory.Json));

        var statusCodes = responses.Select(r => r.StatusCode).Order().ToArray();
        Assert.Equal([HttpStatusCode.Created, HttpStatusCode.Conflict], statusCodes);

        var count = await _factory.WithDbAsync(db => db.Customers.CountAsync(c => c.TaxNumber == taxNumber));
        Assert.Equal(1, count);
    }

    // Straight through the context: the service's pre-check hides this path from the API tests.
    [Fact]
    public async Task SaveChanges_DuplicateTaxNumber_ThrowsDuplicateKeyException()
    {
        var taxNumber = ApiFactory.NewTaxNumber();
        Task<int> SaveAsync() => _factory.WithDbAsync(db =>
        {
            db.Customers.Add(new Customer
            {
                Name = "Test Customer",
                TaxNumber = taxNumber,
                HazardClass = HazardClass.LowHazard,
                EmployeeCount = 10
            });
            return db.SaveChangesAsync();
        });

        await SaveAsync();

        await Assert.ThrowsAsync<DuplicateKeyException>(SaveAsync);
    }
}
