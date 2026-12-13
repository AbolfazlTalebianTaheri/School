using FluentValidation;
using School.Api.Contracts.TeachingClass;
using School.Api.Validators.Messages;
using School.Domain.Enums;

namespace School.Api.Validators.Validations.TeachingClass
{
    public class AddStudentsToClassValidator : AbstractValidator<AddStudentsToClassRequest>
    {
        public AddStudentsToClassValidator()
        {
            RuleFor(x => x.Mode)
                .IsInEnum()
                .WithMessage(TeachingClassValidationMessages.InvalidSelectionMode)
                .NotEqual(StudentSelectionMode.None)
                .WithMessage(TeachingClassValidationMessages.InvalidSelectionMode);

            When(x => x.Mode == StudentSelectionMode.ByCodes, () =>
            {
                RuleFor(x => x.StudentCodes)
                    .NotEmpty()
                    .WithMessage(TeachingClassValidationMessages.RequiredStudentCodes)
                    .Must(c => c.Count <= 500)
                    .WithMessage(TeachingClassValidationMessages.TooManyStudentCodes);

                RuleForEach(x => x.StudentCodes)
                    .InclusiveBetween(100000, 999999)
                    .WithMessage(TeachingClassValidationMessages.InvalidStudentCode);
            });
        }
    }
}
