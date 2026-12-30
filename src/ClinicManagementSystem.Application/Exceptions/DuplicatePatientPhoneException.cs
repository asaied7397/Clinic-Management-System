namespace ClinicManagementSystem.Application.Exceptions;

public class DuplicatePatientPhoneException : ConflictException
{
    public DuplicatePatientPhoneException() : base("A patient with the same phone number already exists.")
    {
    }
}