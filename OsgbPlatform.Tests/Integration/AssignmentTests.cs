using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Tests.Integration;

[Collection(ApiCollection.Name)]
public class AssignmentTests
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public AssignmentTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(UserRole.Manager);
    }

    private Task<HttpResponseMessage> AssignAsync(int contractId, int employeeId, AssignmentRole role) =>
        _client.PostAsJsonAsync(
            $"/api/v1/contracts/{contractId}/assignments", new CreateAssignmentRequest(employeeId, role), ApiFactory.Json);

    private static async Task AssertUnprocessableAsync(HttpResponseMessage response, string expectedDetail)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ApiFactory.Json);
        Assert.Contains(expectedDetail, problem!.Detail);
    }

    [Fact]
    public async Task Create_SpecialistWithMatchingClass_Returns201WithLocation()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.VeryHazardous);
        var employeeId = await _factory.CreateEmployeeAsync(
            true, CertificateType.SafetySpecialist, CertificateClass.A, ApiFactory.Today.AddYears(1));

        var response = await AssignAsync(contractId, employeeId, AssignmentRole.SafetySpecialist);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AssignmentResponse>(ApiFactory.Json);
        Assert.EndsWith($"/api/v1/assignments/{created!.Id}", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Create_ClassBForVeryHazardous_Returns422()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.VeryHazardous);
        var employeeId = await _factory.CreateEmployeeAsync(
            true, CertificateType.SafetySpecialist, CertificateClass.B, ApiFactory.Today.AddYears(1));

        var response = await AssignAsync(contractId, employeeId, AssignmentRole.SafetySpecialist);

        await AssertUnprocessableAsync(response, "valid for VeryHazardous workplaces");
    }

    [Fact]
    public async Task Create_CertificateExpiredYesterday_Returns422()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.LowHazard);
        var employeeId = await _factory.CreateEmployeeAsync(
            true, CertificateType.OccupationalPhysician, null, ApiFactory.Today.AddDays(-1));

        var response = await AssignAsync(contractId, employeeId, AssignmentRole.OccupationalPhysician);

        await AssertUnprocessableAsync(response, "has no valid OccupationalPhysician certificate");
    }

    [Fact]
    public async Task Create_CertificateLastDayToday_Returns201()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.LowHazard);
        var employeeId = await _factory.CreateEmployeeAsync(
            true, CertificateType.OccupationalPhysician, null, ApiFactory.Today);

        var response = await AssignAsync(contractId, employeeId, AssignmentRole.OccupationalPhysician);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_InactiveEmployee_Returns422()
    {
        var contractId = await _factory.CreateContractAsync(HazardClass.LowHazard);
        var employeeId = await _factory.CreateEmployeeAsync(
            false, CertificateType.OccupationalPhysician, null, ApiFactory.Today.AddYears(1));

        var response = await AssignAsync(contractId, employeeId, AssignmentRole.OccupationalPhysician);

        await AssertUnprocessableAsync(response, "is not active");
    }

    [Fact]
    public async Task Create_MissingContract_Returns404()
    {
        var employeeId = await _factory.CreateEmployeeAsync(
            true, CertificateType.OccupationalPhysician, null, ApiFactory.Today.AddYears(1));

        var response = await AssignAsync(999999, employeeId, AssignmentRole.OccupationalPhysician);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
