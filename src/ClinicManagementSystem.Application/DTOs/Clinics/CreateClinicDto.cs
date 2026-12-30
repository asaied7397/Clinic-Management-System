using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.Application.DTOs.Clinics;

public class CreateClinicDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [StringLength(100)]
    public string Specialty { get; set; } = string.Empty;
    [Required]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;
    [Required]
    [StringLength(25)]
    public string Phone { get; set; } = string.Empty;
}