using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;
using OsgbPlatform.Infrastructure.Auth;

namespace OsgbPlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IValidator<LoginRequest> _loginValidator;

        public AuthController(IAuthService authService, IValidator<LoginRequest> loginValidator)
        {
            _authService = authService;
            _loginValidator = loginValidator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [EndpointSummary("Sign in with email and password and get an access token")]
        [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var validation = _loginValidator.Validate(request);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var result = await _authService.LoginAsync(request);

            if (result is null)
            {
                // One response for every failure: it does not reveal whether the account exists or is locked.
                return Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    detail: "Invalid email or password.");
            }

            return Ok(result);
        }

        [HttpGet("me")]
        [EndpointSummary("Get the signed-in user")]
        [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        public ActionResult<CurrentUserResponse> Me()
        {
            // From the token's claims: valid until the token expires, even if the stored user changes.
            return Ok(new CurrentUserResponse(
                int.Parse(User.FindFirst(AuthClaims.UserId)!.Value),
                User.FindFirst(AuthClaims.Email)!.Value,
                User.FindFirst(AuthClaims.Name)!.Value,
                Enum.Parse<UserRole>(User.FindFirst(AuthClaims.Role)!.Value)));
        }
    }
}
