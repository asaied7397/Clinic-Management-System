using System.ComponentModel.DataAnnotations;
using ClinicManagementSystem.Domain.Enums;

namespace ClinicManagementSystem.Application.DTOs.Doctors;

public class UpdateDoctorDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    [Required]
    [EnumDataType(typeof(DoctorTitle))]
    public DoctorTitle? Title { get; set; }
    [Required]
    [Range(0, int.MaxValue)]
    public int? YearsOfExperience { get; set; }
    [Range(1, int.MaxValue)]
    public int ClinicId { get; set; }
}