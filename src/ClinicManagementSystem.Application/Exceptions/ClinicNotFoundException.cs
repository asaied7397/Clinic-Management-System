namespace ClinicManagementSystem.Application.Exceptions;

public class ClinicNotFoundException : Exception
{
    public ClinicNotFoundException(int clinicId) : base($"Clinic with ID {clinicId} was not found.")
    {
    }
}