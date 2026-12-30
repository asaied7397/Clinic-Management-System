using ClinicManagementSystem.Application.DTOs.Clinics;

namespace ClinicManagementSystem.Application.Interfaces.Services;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClinicDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken cancellationToken = default);
    Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}