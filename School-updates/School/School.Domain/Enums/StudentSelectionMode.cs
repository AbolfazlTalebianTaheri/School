namespace School.Domain.Enums
{
    /// <summary>روش انتخاب دانش‌آموزان کلاس: همه‌ی هم‌پایه‌ها، فهرست کد دانش‌آموزی، یا هیچ‌کدام.</summary>
    public enum StudentSelectionMode
    {
        AllOfGrade = 0,
        ByCodes = 1,
        None = 2
    }
}
