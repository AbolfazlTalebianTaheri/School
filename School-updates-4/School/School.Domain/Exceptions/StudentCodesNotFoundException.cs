namespace School.Domain.Exceptions
{
    public class StudentCodesNotFoundException(IEnumerable<int> codes)
        : Exception($"دانش‌آموزی با این کد(ها) پیدا نشد: {string.Join("، ", codes)}")
    {
    }
}
