namespace ClinicManagementSystem.Application.Exceptions;

public class ClinicNotFoundException : BadRequestException
{
    public ClinicNotFoundException(int clinicId) : base($"Clinic with ID {clinicId} was not found.")
    {
    }
}