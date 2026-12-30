using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Domain.Entities;
using ClinicManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Infrastructure.Repositories;

public class ClinicRepository
    : GenericRepository<Clinic>, IClinicRepository
{
    public ClinicRepository(ClinicDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync(c => c.Name == name, cancellationToken);
    }

    public async Task<bool> HasDoctorsAsync(int clinicId, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors.AnyAsync(d => d.ClinicId == clinicId, cancellationToken);
    }
}