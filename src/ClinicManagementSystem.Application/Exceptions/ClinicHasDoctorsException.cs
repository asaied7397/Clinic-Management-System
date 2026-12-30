namespace ClinicManagementSystem.Application.Exceptions;

public class ClinicHasDoctorsException : ConflictException
{
    public ClinicHasDoctorsException(int clinicId, Exception? innerException = null) : base($"Cannot delete clinic {clinicId} because it has associated doctors.", innerException)
    {
    }
}