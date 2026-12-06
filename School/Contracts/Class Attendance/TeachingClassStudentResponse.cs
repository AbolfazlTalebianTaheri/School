
namespace School.Api.Contracts.TeachingClass
{
    public class TeachingClassStudentResponse
    {
        public ushort StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int StudentCode { get; set; }
        public string NationalCode { get; set; } = null!;
    }
}
