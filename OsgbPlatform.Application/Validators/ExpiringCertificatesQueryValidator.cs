using FluentValidation;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Validators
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
