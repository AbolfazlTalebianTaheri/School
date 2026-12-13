namespace School.Api.Constants
{
    public static class TeachingClassUriConstants
    {
        private const string Controller = "teaching-classes";

        // مدیر
        public const string Create = $"{Controller}";
        public const string GetAll = $"{Controller}";
        public const string GetTeachers = $"{Controller}/teachers";
        public const string Delete = $"{Controller}/{{id}}";
        public const string AddStudents = $"{Controller}/{{id}}/students";
        public const string RemoveStudent = $"{Controller}/{{classId}}/students/{{studentId}}";

        // مدیر و معلم
        public const string GetStudents = $"{Controller}/{{id}}/students";

        // معلم
        public const string GetMyClasses = $"{Controller}/my-classes";
        public const string GetAttendance = $"{Controller}/{{id}}/attendance";
        public const string SaveAttendance = $"{Controller}/{{id}}/attendance";
        // والدین
        public const string GetMyStudentAttendance = $"{Controller}/my-student/attendance";
    }
}
