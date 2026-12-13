using School.Domain.Enums;

namespace School.Application.DTOs
{
    public class AddStudentsToClassDto
    {
        public ushort TeachingClassId { get; set; }
        public StudentSelectionMode Mode { get; set; } = StudentSelectionMode.ByCodes;
        public List<int> StudentCodes { get; set; } = new();
    }
}
