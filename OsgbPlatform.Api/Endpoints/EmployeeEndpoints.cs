using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Application.Services;

namespace OsgbPlatform.Api.Endpoints
{
    public static class EmployeeEndpoints
    {
        public static void MapEmployeeEndpoints(this WebApplication app)
        {
            var group = app.NewVersionedApi("Employees")
                .MapGroup("/api/v{version:apiVersion}/employees")
                .HasApiVersion(1.0)
                .WithTags("Employees")
                .RequireAuthorization()
                .ProducesProblem(StatusCodes.Status401Unauthorized);

            group.MapGet("/", async Task<Results<Ok<PagedResponse<EmployeeResponse>>, ValidationProblem>> (
                bool? isActive,
                IEmployeeService employeeService,
                IValidator<PaginationQuery> paginationValidator,
                CancellationToken cancellationToken,
                int page = 1,
                int pageSize = PaginationQuery.DefaultPageSize) =>
            {
                var validation = paginationValidator.Validate(new PaginationQuery(page, pageSize));

                if (!validation.IsValid)
                {
                    return TypedResults.ValidationProblem(validation.ToDictionary());
                }

                return TypedResults.Ok(await employeeService.GetAllAsync(isActive, page, pageSize, cancellationToken));
            })
            .WithSummary("List employees one page at a time, optionally filtered by active status")
            // ProducesProblem, not ValidationProblem: binding failures (page=abc) return no errors field.
            .ProducesProblem(StatusCodes.Status400BadRequest);

            group.MapGet("/{id:int}", async Task<Results<Ok<EmployeeResponse>, NotFound>> (
                int id,
                IEmployeeService employeeService,
                CancellationToken cancellationToken) =>
            {
                var employee = await employeeService.GetByIdAsync(id, cancellationToken);

                if (employee is null)
                {
                    return TypedResults.NotFound();
                }

                return TypedResults.Ok(employee);
            })
            .WithSummary("Get an employee by id")
            // UseStatusCodePages adds a ProblemDetails body to the 404.
            .ProducesProblem(StatusCodes.Status404NotFound);
        }
    }
}
