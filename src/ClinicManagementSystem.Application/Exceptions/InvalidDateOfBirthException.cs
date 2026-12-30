namespace ClinicManagementSystem.Application.Exceptions;

public class InvalidDateOfBirthException : BadRequestException
{
    public InvalidDateOfBirthException() : base("Date of birth is required and cannot be in the future.")
    {
    }
}