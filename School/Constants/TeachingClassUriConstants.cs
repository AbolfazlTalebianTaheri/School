
namespace School.Api.Constants
{
    public static class TeachingClassUriConstants
    {
        private const string Controller = "teaching-classes";
        public const string Create = $"{Controller}";
        public const string GetMyClasses =$"{Controller}/my-classes";
        public const string GetStudents =$"{Controller}/{{id}}/students";
        public const string AddStudent =$"{Controller}/{{id}}/students";
        public const string RemoveStudent =$"{Controller}/{{classId}}/students/{{studentId}}";
    }
}
