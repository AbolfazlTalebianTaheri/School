namespace School.Api.Validators.Messages
{
    public static class TeachingClassValidationMessages
    {
        public const string RequiredClassName = "نام کلاس اجباریست";
        public const string InvalidClassNameLength = "نام کلاس باید بین ۲ تا ۱۰۰ حرف باشد";
        public const string RequiredTeacher = "معلم را انتخاب کنید";
        public const string RequiredLesson = "درس را انتخاب کنید";
        public const string InvalidSelectionMode = "روش انتخاب دانش‌آموزان نامعتبر است";
        public const string RequiredStudentCodes = "حداقل یک کد دانش‌آموزی وارد کنید";
        public const string InvalidStudentCode = "هر کد دانش‌آموزی باید دقیقاً ۶ رقم باشد";
        public const string TooManyStudentCodes = "در هر بار حداکثر ۵۰۰ کد قابل ثبت است";
        public const string RequiredAttendanceItems = "حداقل یک دانش‌آموز را برای ثبت انتخاب کنید";
        public const string InvalidAttendanceStatus = "وضعیت حضور و غیاب نامعتبر است";
        public const string InvalidDelayMinutes = "دقیقه‌ی تاخیر باید بین ۱ تا ۲۴۰ باشد";
    }
}
