namespace ClinicManagementSystem.Application.Exceptions;

public abstract class ConflictException : Exception
{
    protected ConflictException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}