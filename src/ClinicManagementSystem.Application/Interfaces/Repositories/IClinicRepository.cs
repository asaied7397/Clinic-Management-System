using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Interfaces.Repositories;

public interface IClinicRepository : IGenericRepository<Clinic>
{
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasDoctorsAsync(int clinicId, CancellationToken cancellationToken = default);
}