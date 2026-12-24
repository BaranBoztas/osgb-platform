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
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _contractService;
        private readonly IValidator<CreateContractRequest> _createValidator;
        private readonly IValidator<UpdateContractRequest> _updateValidator;

        public ContractsController(
            IContractService contractService,
            IValidator<CreateContractRequest> createValidator,
            IValidator<UpdateContractRequest> updateValidator)
        {
            _contractService = contractService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPost("customers/{customerId:int}/contracts")]
        [EndpointSummary("Create a contract for a customer (as Draft)")]
        [ProducesResponseType<ContractResponse>(StatusCodes.Status201Created, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<ContractResponse>> Create(int customerId, CreateContractRequest request, CancellationToken cancellationToken)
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

            var created = await _contractService.CreateAsync(customerId, request, cancellationToken);

            if (created is null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("customers/{customerId:int}/contracts")]
        [EndpointSummary("List the contracts of a customer")]
        [ProducesResponseType<List<ContractResponse>>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<List<ContractResponse>>> GetByCustomer(int customerId, CancellationToken cancellationToken)
        {
            var contracts = await _contractService.GetByCustomerAsync(customerId, cancellationToken);

            if (contracts is null)
            {
                return NotFound();
            }

            return Ok(contracts);
        }

        [HttpGet("contracts/{id:int}")]
        [EndpointSummary("Get a contract with its customer name, assignments and version")]
        [ProducesResponseType<ContractDetailResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<ContractDetailResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var contract = await _contractService.GetDetailAsync(id, cancellationToken);

            if (contract is null)
            {
                return NotFound();
            }

            return Ok(contract);
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPatch("contracts/{id:int}")]
        [EndpointSummary("Update the monthly fee and end date of a contract (optimistic concurrency)")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
        public async Task<IActionResult> Update(int id, UpdateContractRequest request, CancellationToken cancellationToken)
        {
            var validation = _updateValidator.Validate(request);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            if (!await _contractService.UpdateAsync(id, request, cancellationToken))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
