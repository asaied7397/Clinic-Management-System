using System.ComponentModel.DataAnnotations;
using ClinicManagementSystem.Domain.Enums;

namespace ClinicManagementSystem.Application.DTOs.Patients;

public class CreatePatientDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;
    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }
    [Required]
    public DateOnly? DateOfBirth { get; set; }
    [Required]
    [EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}