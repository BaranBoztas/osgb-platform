using FluentValidation;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Validators
{
    public class PaginationQueryValidator : AbstractValidator<PaginationQuery>
    {
        public PaginationQueryValidator()
        {
            // Error keys match the query parameter names on both controllers and Minimal API.
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1)
                .OverridePropertyName("page");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, PaginationQuery.MaxPageSize)
                .OverridePropertyName("pageSize");
        }
    }
}
