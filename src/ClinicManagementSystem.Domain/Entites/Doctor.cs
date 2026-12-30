using ClinicManagementSystem.Domain.Common;
using ClinicManagementSystem.Domain.Enums;

namespace ClinicManagementSystem.Domain.Entities;

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DoctorTitle Title { get; set; }

    public int YearsOfExperience { get; set; }

    public int ClinicId { get; set; }

    public Clinic Clinic { get; set; } = null!;
}