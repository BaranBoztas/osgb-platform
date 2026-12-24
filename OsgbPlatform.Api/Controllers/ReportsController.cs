using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Reports;
using OsgbPlatform.Application.Services;

namespace OsgbPlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly ICertificateService _certificateService;
        private readonly IValidator<ExpiringCertificatesQuery> _expiringValidator;
        private readonly IReportQueries _reportQueries;

        public ReportsController(
            ICertificateService certificateService,
            IValidator<ExpiringCertificatesQuery> expiringValidator,
            IReportQueries reportQueries)
        {
            _certificateService = certificateService;
            _expiringValidator = expiringValidator;
            _reportQueries = reportQueries;
        }

        [HttpGet("expiring-certificates")]
        [EndpointSummary("Certificates that expire within the given number of days, expired ones included")]
        [ProducesResponseType<IReadOnlyList<ExpiringCertificateResponse>>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        public async Task<ActionResult<IReadOnlyList<ExpiringCertificateResponse>>> GetExpiringCertificates(
            CancellationToken cancellationToken,
            int withinDays = ExpiringCertificatesQuery.DefaultWithinDays)
        {
            var validation = _expiringValidator.Validate(new ExpiringCertificatesQuery(withinDays));

            if (!validation.IsValid)
            {
                // Same 400 shape as the automatic [ApiController] response.
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            return Ok(await _certificateService.GetExpiringAsync(withinDays, cancellationToken));
        }

        [HttpGet("professional-workload")]
        [EndpointSummary("Active contracts and customers per employee, ranked by contract count")]
        [ProducesResponseType<IReadOnlyList<ProfessionalWorkloadResponse>>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        public async Task<ActionResult<IReadOnlyList<ProfessionalWorkloadResponse>>> GetProfessionalWorkload(CancellationToken cancellationToken)
        {
            // Ok(): ActionResult<T> has no implicit conversion from an interface type.
            return Ok(await _reportQueries.GetProfessionalWorkloadAsync(cancellationToken));
        }
    }
}
