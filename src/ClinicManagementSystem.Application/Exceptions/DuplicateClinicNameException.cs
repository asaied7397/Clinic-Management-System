namespace ClinicManagementSystem.Application.Exceptions;

public class DuplicateClinicNameException : Exception
{
    public DuplicateClinicNameException(string name) : base($"A clinic with the name '{name}' already exists.")
    {
    }
}