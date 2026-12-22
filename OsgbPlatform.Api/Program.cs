using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OsgbPlatform.Api.Auth;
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

// Strict: numbers are only JSON numbers, so the OpenAPI document does not describe them as "integer or string".
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
// Minimal API and the OpenAPI document do not read the MVC JSON options.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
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
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<IValidator<CreateCustomerRequest>, CreateCustomerRequestValidator>();
builder.Services.AddScoped<IValidator<PaginationQuery>, PaginationQueryValidator>();
builder.Services.AddScoped<IValidator<CreateCertificateRequest>, CreateCertificateRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateCertificateValidityRequest>, UpdateCertificateValidityRequestValidator>();
builder.Services.AddScoped<IValidator<ExpiringCertificatesQuery>, ExpiringCertificatesQueryValidator>();
builder.Services.AddScoped<IValidator<CreateContractRequest>, CreateContractRequestValidator>();
builder.Services.AddScoped<IValidator<CreateAssignmentRequest>, CreateAssignmentRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateContractRequest>, UpdateContractRequestValidator>();
builder.Services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();

builder.Services.AddIdentityCore<AppUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 10;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<OsgbDbContext>();

// Fail at startup with a readable message if the key is missing or too short.
builder.Services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateOnStart();
builder.Services.AddSingleton<JwtTokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
// Read from JwtOptions when first needed, not here: configuration added later (tests) still applies.
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;
        // Keep claim names as issued ("sub", "role") instead of mapping them to long URIs.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = AuthClaims.Name,
            RoleClaimType = AuthClaims.Role
        };
    });

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    // Validators report "TaxNumber", the JSON reader "$.taxNumber"; clients get the JSON field name for both.
    if (context.ProblemDetails is HttpValidationProblemDetails problem)
    {
        problem.Errors = problem.Errors
            .GroupBy(
                error => JsonNamingPolicy.CamelCase.ConvertName(error.Key.StartsWith("$.") ? error.Key[2..] : error.Key),
                error => error.Value)
            .ToDictionary(group => group.Key, group => group.SelectMany(messages => messages).ToArray());
    }
});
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
    .AddOpenApi(options => options.Document.AddDocumentTransformer<BearerSecurityTransformer>());

const string FrontendCorsPolicy = "Frontend";
// Missing or empty section -> no origin is allowed.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy => policy
    // Exact origins only (scheme://host:port, no trailing slash).
    .WithOrigins(allowedOrigins)
    .WithMethods("GET", "POST", "PATCH")
    .WithHeaders("Authorization", "Content-Type")
    .WithExposedHeaders("Location")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await DemoUsers.EnsureCreatedAsync(app);
}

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

app.UseAuthentication();
app.UseAuthorization();

// Every controller needs a token unless an action opts out with [AllowAnonymous].
app.MapControllers().RequireAuthorization();
app.MapEmployeeEndpoints();

app.Run();
