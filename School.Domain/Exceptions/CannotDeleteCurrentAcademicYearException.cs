namespace School.Domain.Exceptions
{
    public class CannotDeleteCurrentAcademicYearException(string message) : Exception(message)
    {
    }
}
