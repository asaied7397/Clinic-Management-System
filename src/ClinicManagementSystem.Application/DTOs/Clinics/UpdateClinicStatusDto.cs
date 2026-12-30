using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.Application.DTOs.Clinics;

public class UpdateClinicStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}