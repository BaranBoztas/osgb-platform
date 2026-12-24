using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OsgbPlatform.Api.Auth;
using OsgbPlatform.Api.Endpoints;
using OsgbPlatform.Api.ExceptionHandlers;
using OsgbPlatform.Application;
using OsgbPlatform.Infrastructure;
using OsgbPlatform.Infrastructure.Auth;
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

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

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
