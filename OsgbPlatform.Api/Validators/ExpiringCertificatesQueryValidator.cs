using FluentValidation;
using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Validators
{
    public class ExpiringCertificatesQueryValidator : AbstractValidator<ExpiringCertificatesQuery>
    {
        public ExpiringCertificatesQueryValidator()
        {
            // Error key matches the query parameter name.
            RuleFor(x => x.WithinDays)
                .InclusiveBetween(1, ExpiringCertificatesQuery.MaxWithinDays)
                .OverridePropertyName("withinDays");
        }
    }
}
