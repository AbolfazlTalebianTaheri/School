using FluentValidation;
using School.Api.Contracts.TeachingClass;
using School.Api.Validators.Messages;
using School.Domain.Enums;

namespace School.Api.Validators.Validations.TeachingClass
{
    public class SaveClassAttendanceValidator : AbstractValidator<SaveClassAttendanceRequest>
    {
        public SaveClassAttendanceValidator()
        {
            RuleFor(x => x.Items)
                .NotEmpty()
                .WithMessage(TeachingClassValidationMessages.RequiredAttendanceItems);

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.Status)
                    .IsInEnum()
                    .WithMessage(TeachingClassValidationMessages.InvalidAttendanceStatus);

                item.RuleFor(i => i.DelayMinutes)
                    .NotNull()
                    .WithMessage(TeachingClassValidationMessages.InvalidDelayMinutes)
                    .InclusiveBetween(1, 240)
                    .WithMessage(TeachingClassValidationMessages.InvalidDelayMinutes)
                    .When(i => i.Status == ClassAttendanceStatus.Late);
            });
        }
    }
}
