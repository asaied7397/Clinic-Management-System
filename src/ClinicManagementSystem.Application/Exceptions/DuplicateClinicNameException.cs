namespace ClinicManagementSystem.Application.Exceptions;

public class DuplicateClinicNameException : ConflictException
{
    public DuplicateClinicNameException(string name) : base($"A clinic with the name '{name}' already exists.")
    {
    }
}