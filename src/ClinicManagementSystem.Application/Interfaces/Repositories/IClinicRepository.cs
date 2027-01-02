using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Interfaces.Repositories;

public interface IClinicRepository : IGenericRepository<Clinic>
{
    Task<bool> HasDoctorsAsync(int clinicId, CancellationToken cancellationToken = default);
}