using ClinicManagementSystem.Application.DTOs.Patients;

namespace ClinicManagementSystem.Application.Interfaces.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PatientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PatientDto?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default);
    Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}