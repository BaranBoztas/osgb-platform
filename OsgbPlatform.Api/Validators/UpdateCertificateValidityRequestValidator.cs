using FluentValidation;
using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Validators
{
    public class UpdateCertificateValidityRequestValidator : AbstractValidator<UpdateCertificateValidityRequest>
    {
        public UpdateCertificateValidityRequestValidator()
        {
            // An empty body arrives as 0001-01-01.
            RuleFor(x => x.ValidUntil)
                .NotEmpty();
        }
    }
}
