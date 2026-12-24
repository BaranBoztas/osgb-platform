using FluentValidation;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Validators
{
    public class CreateContractRequestValidator : AbstractValidator<CreateContractRequest>
    {
        public CreateContractRequestValidator()
        {
            // A missing startDate arrives as 0001-01-01.
            RuleFor(x => x.StartDate)
                .NotEmpty();

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("End date must be after the start date.")
                .When(x => x.EndDate is not null);

            // Matches the decimal(12,2) column; trailing zeros are ignored.
            RuleFor(x => x.MonthlyFee)
                .GreaterThan(0)
                .PrecisionScale(12, 2, true);
        }
    }
}
