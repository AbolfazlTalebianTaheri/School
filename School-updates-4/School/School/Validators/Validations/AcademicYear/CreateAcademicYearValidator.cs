using FluentValidation;
using School.Api.Contracts.AcademicYear;

namespace School.Api.Validators.Validations.AcademicYear
{
    public class CreateAcademicYearValidator : AbstractValidator<CreateAcademicYearRequest>
    {
        public CreateAcademicYearValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("عنوان سال تحصیلی اجباری است.")
                .Length(3, 20).WithMessage("عنوان سال تحصیلی باید بین ۳ تا ۲۰ حرف باشد.");

            RuleFor(x => x.StartDate)
                .NotEqual(default(DateOnly)).WithMessage("تاریخ شروع اجباری است.");

            RuleFor(x => x.EndDate)
                .NotEqual(default(DateOnly)).WithMessage("تاریخ پایان اجباری است.")
                .GreaterThan(x => x.StartDate).WithMessage("تاریخ پایان باید بعد از تاریخ شروع باشد.");
        }
    }
}
