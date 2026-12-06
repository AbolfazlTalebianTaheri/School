
namespace School.Api.Contracts.TeachingClass
{
    public class CreateTeachingClassRequest
    {
        public string ClassName { get; set; } = null!;
        public ushort TeacherId { get; set; }
        public ushort LessonId { get; set; }
    }
}
