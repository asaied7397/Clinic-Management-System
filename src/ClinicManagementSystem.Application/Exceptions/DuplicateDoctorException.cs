namespace ClinicManagementSystem.Application.Exceptions;

public class DuplicateDoctorException : ConflictException
{
    public DuplicateDoctorException(string field) : base($"A doctor with the same {field} already exists.")
    {
    }
}