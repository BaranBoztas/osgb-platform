using FluentValidation;
using OsgbPlatform.Api.Dtos;

namespace OsgbPlatform.Api.Validators
{
    // Format only; whether the employee exists and is active is checked in AssignmentService (422).
    public class CreateAssignmentRequestValidator : AbstractValidator<CreateAssignmentRequest>
    {
        public CreateAssignmentRequestValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0);

            RuleFor(x => x.Role)
                .IsInEnum();
        }
    }
}
