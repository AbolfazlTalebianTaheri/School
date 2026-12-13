using School.Domain.Enums;

namespace School.Api.Contracts.TeachingClass
{
    public class AddStudentsToClassRequest
    {
        public StudentSelectionMode Mode { get; set; } = StudentSelectionMode.ByCodes;
        public List<int> StudentCodes { get; set; } = new();
    }
}
