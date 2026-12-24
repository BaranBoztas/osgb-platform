using FluentValidation;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Validators
{
    // endDate vs the stored startDate is checked in ContractService (422).
    public class UpdateContractRequestValidator : AbstractValidator<UpdateContractRequest>
    {
        public UpdateContractRequestValidator()
        {
            RuleFor(x => x.MonthlyFee)
                .GreaterThan(0)
                .PrecisionScale(12, 2, true);

            // Without a version the update could overwrite another change.
            RuleFor(x => x.Version)
                .NotEmpty().WithMessage("Version is required: send the version from the last GET of this contract.");
        }
    }
}
