namespace School.Application.DTOs
{
    /// <summary>کد ملی عمداً در این DTO نیست: ورود والدین با کد ملی دانش‌آموز است و معلم نباید آن را ببیند.</summary>
    public class TeachingClassStudentDto
    {
        public ushort StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int StudentCode { get; set; }
    }
}
