using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Interfaces.Repositories;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken cancellationToken = default);
    Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken cancellationToken = default);
}