namespace School.Api.Contracts.AcademicYear
{
    public class CreateAcademicYearRequest
    {
        public string Title { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool MakeCurrent { get; set; }
    }

    public class AcademicYearResponse
    {
        public ushort Id { get; set; }
        public string Title { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsCurrent { get; set; }
    }
}
