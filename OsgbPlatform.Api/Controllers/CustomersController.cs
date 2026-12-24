using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsgbPlatform.Application.Auth;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IValidator<CreateCustomerRequest> _createValidator;
        private readonly IValidator<PaginationQuery> _paginationValidator;

        public CustomersController(
            ICustomerService customerService,
            IValidator<CreateCustomerRequest> createValidator,
            IValidator<PaginationQuery> paginationValidator)
        {
            _customerService = customerService;
            _createValidator = createValidator;
            _paginationValidator = paginationValidator;
        }

        // OpenAPI metadata only; keep in sync with what the actions return.
        // No Async suffix on action names: MVC trims it and CreatedAtAction(nameof(...)) would not match.
        [HttpGet]
        [EndpointSummary("List customers one page at a time, optionally filtered by hazard class")]
        [ProducesResponseType<PagedResponse<CustomerResponse>>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        public async Task<ActionResult<PagedResponse<CustomerResponse>>> GetAll(
            HazardClass? hazardClass,
            CancellationToken cancellationToken,
            int page = 1,
            int pageSize = PaginationQuery.DefaultPageSize)
        {
            var validation = _paginationValidator.Validate(new PaginationQuery(page, pageSize));

            if (!validation.IsValid)
            {
                // Same 400 shape as the automatic [ApiController] response.
                foreach (var error in validation.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            return Ok(await _customerService.GetAllAsync(hazardClass, page, pageSize, cancellationToken));
        }

        [HttpGet("{id:int}")]
        [EndpointSummary("Get a customer by id")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK, "application/json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
        public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var customer = await _customerService.GetByIdAsync(id, cancellationToken);

            if (customer is null)
            {
                return NotFound();
            }

            return Ok(customer);
        }

        [Authorize(Roles = nameof(UserRole.Manager))]
        [HttpPost]
        [EndpointSummary("Create a customer")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created, "application/json")]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
        public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken cancellationToken)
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

            // A duplicate tax number throws ConflictException -> 409.
            var created = await _customerService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}
