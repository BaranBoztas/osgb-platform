using FluentValidation;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Validators
{
    // Duplicate tax numbers are checked in the service (409), not here: check-then-act race.
    public class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
    {
        public CreateCustomerRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            // Tax identification number of a legal entity: 10 digits, no checksum.
            RuleFor(x => x.TaxNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Length(10)
                .Matches(@"^\d{10}$").WithMessage("Tax number must contain digits only.");

            RuleFor(x => x.HazardClass)
                .IsInEnum();

            RuleFor(x => x.EmployeeCount)
                .GreaterThan(0);
        }
    }
}
