
using School.Domain.Enums;

namespace School.Api.Contracts.TeachingClass
{
    public class TeachingClassResponse
    {
        public ushort Id { get; set; }
        public string ClassName { get; set; } = null!;
        public string LessonName { get; set; } = null!;
        public Grade_Level Grade_Level { get; set; }
        public Field_Of_Study Field_Of_Study { get; set; }
    }
}
