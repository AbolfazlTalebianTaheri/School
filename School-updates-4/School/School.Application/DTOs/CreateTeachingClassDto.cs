using School.Domain.Enums;

namespace School.Application.DTOs
{
    public class CreateTeachingClassDto
    {
        public string ClassName { get; set; } = null!;
        public ushort TeacherId { get; set; }
        public ushort LessonId { get; set; }
        public StudentSelectionMode StudentSelection { get; set; } = StudentSelectionMode.AllOfGrade;
        public List<int> StudentCodes { get; set; } = new();
    }
}
