namespace School.Domain.Exceptions
{
    public class InvalidUserIdentityException(string message) : Exception(message)
    {
    }
}
