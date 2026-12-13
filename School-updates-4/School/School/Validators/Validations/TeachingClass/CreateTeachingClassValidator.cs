using FluentValidation;
using School.Api.Contracts.TeachingClass;
using School.Api.Validators.Messages;
using School.Domain.Enums;

namespace School.Api.Validators.Validations.TeachingClass
{
    public class CreateTeachingClassValidator : AbstractValidator<CreateTeachingClassRequest>
    {
        public CreateTeachingClassValidator()
        {
            RuleFor(x => x.ClassName)
                .NotEmpty()
                .WithMessage(TeachingClassValidationMessages.RequiredClassName)
                .Length(2, 100)
                .WithMessage(TeachingClassValidationMessages.InvalidClassNameLength);

            RuleFor(x => x.TeacherId)
                .GreaterThan((ushort)0)
                .WithMessage(TeachingClassValidationMessages.RequiredTeacher);

            RuleFor(x => x.LessonId)
                .GreaterThan((ushort)0)
                .WithMessage(TeachingClassValidationMessages.RequiredLesson);

            RuleFor(x => x.StudentSelection)
                .IsInEnum()
                .WithMessage(TeachingClassValidationMessages.InvalidSelectionMode);

            When(x => x.StudentSelection == StudentSelectionMode.ByCodes, () =>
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
