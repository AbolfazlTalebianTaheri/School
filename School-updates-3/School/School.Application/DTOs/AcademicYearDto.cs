namespace School.Application.DTOs
{
    public class AcademicYearDto
    {
        public ushort Id { get; set; }
        public string Title { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsCurrent { get; set; }
    }

    public class CreateAcademicYearDto
    {
        public string Title { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool MakeCurrent { get; set; }
    }
}
