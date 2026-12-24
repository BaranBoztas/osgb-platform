using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;

namespace OsgbPlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    // No [controller] token: the collection is under its employee, a single certificate at its own address.
    [Route("api/v{version:apiVersion}")]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;
        private readonly IValidator<CreateCertificateRequest> _createValidator;
        private readonly IValidator<UpdateCertificateValidityRequest> _updateValidityValidator;

        public CertificatesController(
            ICertificateService certificateService,
            IValidator<CreateCertificateRequest> createValidator,
            IValidator<UpdateCertificateValidityRequest> updateValidityValidator)
        {
            _certificateService = certificateService;
            _createValidator = createValidator;
            _updateValidityValidator = updateValidityValidator;
        }

        [HttpGet("employees/{employeeId:int}/certificates")]
        [EndpointSummary("List the certificates of an employee")]
        [ProducesResponseType<List<CertificateResponse>>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<List<CertificateResponse>>> GetByEmployee(int employeeId, CancellationToken cancellationToken)
        {
            var certificates = await _certificateService.GetByEmployeeAsync(employeeId, cancellationToken);

            if (certificates is null)
            {
                return NotFound();
            }

            return Ok(certificates);
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPost("employees/{employeeId:int}/certificates")]
        [EndpointSummary("Add a certificate to an employee")]
        [ProducesResponseType<CertificateResponse>(StatusCodes.Status201Created, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<CertificateResponse>> Create(int employeeId, CreateCertificateRequest request, CancellationToken cancellationToken)
        {
            var validation = _createValidator.Validate(request);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var created = await _certificateService.CreateAsync(employeeId, request, cancellationToken);

            if (created is null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("certificates/{id:int}")]
        [EndpointSummary("Get a certificate by id")]
        [ProducesResponseType<CertificateResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<CertificateResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var certificate = await _certificateService.GetByIdAsync(id, cancellationToken);

            if (certificate is null)
            {
                return NotFound();
            }

            return Ok(certificate);
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPatch("certificates/{id:int}")]
        [EndpointSummary("Update the validity date of a certificate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<IActionResult> UpdateValidity(int id, UpdateCertificateValidityRequest request, CancellationToken cancellationToken)
        {
            var validation = _updateValidityValidator.Validate(request);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            if (!await _certificateService.UpdateValidUntilAsync(id, request.ValidUntil, cancellationToken))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
