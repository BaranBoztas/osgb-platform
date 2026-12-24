using FluentValidation;
using OsgbPlatform.Application.Dtos;
using OsgbPlatform.Domain.Enums;

namespace OsgbPlatform.Application.Validators
{
    public class CreateCertificateRequestValidator : AbstractValidator<CreateCertificateRequest>
    {
        public CreateCertificateRequestValidator()
        {
            RuleFor(x => x.Type)
                .IsInEnum();

            // No IsInEnum for Class: a missing nullable enum is null, an unknown name fails JSON reading.
            RuleFor(x => x.Class)
                .NotNull().WithMessage("A safety specialist certificate must have a class (A, B or C).")
                .When(x => x.Type == CertificateType.SafetySpecialist);

            RuleFor(x => x.Class)
                .Null().WithMessage("Only safety specialist certificates have a class.")
                .When(x => x.Type != CertificateType.SafetySpecialist);

            RuleFor(x => x.DocumentNumber)
                .NotEmpty()
                .MaximumLength(50);

            // A missing date arrives as 0001-01-01. Past dates are accepted: an expired certificate may be recorded.
            RuleFor(x => x.ValidUntil)
                .NotEmpty();
        }
    }
}
