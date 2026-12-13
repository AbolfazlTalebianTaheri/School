using School.Domain.Enums;

namespace School.Application.DTOs
{
    public class ClassAttendanceItemDto
    {
        public ushort StudentId { get; set; }
        public ClassAttendanceStatus Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    public class ClassAttendanceRowDto
    {
        public ushort StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int StudentCode { get; set; }
        /// <summary>null = برای این تاریخ هنوز ثبت نشده</summary>
        public ClassAttendanceStatus? Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    /// <summary>یک سابقه‌ی حضور و غیاب کلاسی از دید والدین</summary>
    public class StudentClassAttendanceDto
    {
        public DateOnly Date { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public ClassAttendanceStatus Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    public class ClassAttendanceSheetDto
    {
        public ushort TeachingClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public DateOnly Date { get; set; }
        public List<ClassAttendanceRowDto> Rows { get; set; } = new();
    }
}
