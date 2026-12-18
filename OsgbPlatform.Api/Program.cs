using System.Text.Json.Serialization;
using Asp.Versioning;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Api.Data;
using OsgbPlatform.Api.Dtos;
using OsgbPlatform.Api.Endpoints;
using OsgbPlatform.Api.ExceptionHandlers;
using OsgbPlatform.Api.Reports;
using OsgbPlatform.Api.Services;
using OsgbPlatform.Api.Validators;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Keep validation messages in English regardless of the machine's culture.
ValidatorOptions.Global.LanguageManager.Enabled = false;

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
// Minimal API and the OpenAPI document do not read the MVC JSON options.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
// Minimal API binding failures return 400 in every environment instead of throwing (500).
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

// Fail at startup if the connection string is missing, not at the first request.
var connectionString = builder.Configuration.GetConnectionString("Osgb")
    ?? throw new InvalidOperationException("Connection string 'Osgb' is not configured (see README, Getting started).");

// Migrations are not applied at startup.
builder.Services.AddDbContext<OsgbDbContext>(options => options
    .UseSqlServer(connectionString)
    .UseSeeding((context, _) => SeedData.Seed(context))
    .UseAsyncSeeding((context, _, cancellationToken) => SeedData.SeedAsync(context, cancellationToken)));

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ICertificateService, CertificateService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IReportQueries, ReportQueries>();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<IValidator<CreateCustomerRequest>, CreateCustomerRequestValidator>();
builder.Services.AddScoped<IValidator<PaginationQuery>, PaginationQueryValidator>();
builder.Services.AddScoped<IValidator<CreateCertificateRequest>, CreateCertificateRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateCertificateValidityRequest>, UpdateCertificateValidityRequestValidator>();
builder.Services.AddScoped<IValidator<ExpiringCertificatesQuery>, ExpiringCertificatesQueryValidator>();
builder.Services.AddScoped<IValidator<CreateContractRequest>, CreateContractRequestValidator>();
builder.Services.AddScoped<IValidator<CreateAssignmentRequest>, CreateAssignmentRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateContractRequest>, UpdateContractRequestValidator>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ConflictExceptionHandler>();
builder.Services.AddExceptionHandler<UnprocessableEntityExceptionHandler>();

builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.ReportApiVersions = true;
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    })
    .AddOpenApi();

const string FrontendCorsPolicy = "Frontend";
// Missing or empty section -> no origin is allowed.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy => policy
    // Exact origins only (scheme://host:port, no trailing slash).
    .WithOrigins(allowedOrigins)
    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
    .WithHeaders("Content-Type")
    .WithExposedHeaders("Location")));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Before authorization: preflight requests are answered here.
app.UseCors(FrontendCorsPolicy);

app.UseAuthorization();

app.MapControllers();
app.MapEmployeeEndpoints();

app.Run();
