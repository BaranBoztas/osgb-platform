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
    [Route("api/v{version:apiVersion}")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        private readonly IValidator<CreateAssignmentRequest> _createValidator;

        public AssignmentsController(IAssignmentService assignmentService, IValidator<CreateAssignmentRequest> createValidator)
        {
            _assignmentService = assignmentService;
            _createValidator = createValidator;
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPost("contracts/{contractId:int}/assignments")]
        [EndpointSummary("Assign an employee to a contract")]
        [ProducesResponseType<AssignmentResponse>(StatusCodes.Status201Created, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<ActionResult<AssignmentResponse>> Create(int contractId, CreateAssignmentRequest request, CancellationToken cancellationToken)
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

            var created = await _assignmentService.CreateAsync(contractId, request, cancellationToken);

            if (created is null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("assignments/{id:int}")]
        [EndpointSummary("Get an assignment by id")]
        [ProducesResponseType<AssignmentResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<AssignmentResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var assignment = await _assignmentService.GetByIdAsync(id, cancellationToken);

            if (assignment is null)
            {
                return NotFound();
            }

            return Ok(assignment);
        }
    }
}
