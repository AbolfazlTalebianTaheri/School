using School.Domain.Enums;

namespace School.Api.Contracts.TeachingClass
{
    public class TeachingClassResponse
    {
        public ushort Id { get; set; }
        public string ClassName { get; set; } = null!;
        public ushort LessonId { get; set; }
        public string LessonName { get; set; } = null!;
        public Grade_Level Grade_Level { get; set; }
        public Field_Of_Study Field_Of_Study { get; set; }
        public ushort TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
    }
}
