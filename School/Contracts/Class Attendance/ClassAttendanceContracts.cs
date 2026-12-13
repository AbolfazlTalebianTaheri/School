using School.Domain.Enums;

namespace School.Api.Contracts.TeachingClass
{
    public class ClassAttendanceItemRequest
    {
        public ushort StudentId { get; set; }
        public ClassAttendanceStatus Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    public class SaveClassAttendanceRequest
    {
        public List<ClassAttendanceItemRequest> Items { get; set; } = new();
    }

    public class ClassAttendanceRowResponse
    {
        public ushort StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int StudentCode { get; set; }
        public ClassAttendanceStatus? Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    public class StudentClassAttendanceResponse
    {
        public DateOnly Date { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public ClassAttendanceStatus Status { get; set; }
        public int? DelayMinutes { get; set; }
    }

    public class ClassAttendanceSheetResponse
    {
        public ushort TeachingClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public DateOnly Date { get; set; }
        public List<ClassAttendanceRowResponse> Rows { get; set; } = new();
    }
}
