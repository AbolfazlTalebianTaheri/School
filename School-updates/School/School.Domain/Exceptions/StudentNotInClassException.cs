namespace School.Domain.Exceptions
{
    public class StudentNotInClassException(string message) : Exception(message)
    {
    }
}
