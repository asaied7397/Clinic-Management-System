using ClinicManagementSystem.Application.DTOs.Doctors;

namespace ClinicManagementSystem.Application.Interfaces.Services;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DoctorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}