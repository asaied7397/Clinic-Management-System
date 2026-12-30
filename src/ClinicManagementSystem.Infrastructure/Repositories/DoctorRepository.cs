using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Domain.Entities;
using ClinicManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Infrastructure.Repositories;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ClinicDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().Include(d => d.Clinic).ToListAsync(cancellationToken);
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();

        if (excludeId.HasValue)
        {
            query = query.Where(d => d.Id != excludeId.Value);
        }

        return await query.AnyAsync(d => d.Email == email, cancellationToken);
    }

    public async Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();

        if (excludeId.HasValue)
        {
            query = query.Where(d => d.Id != excludeId.Value);
        }

        return await query.AnyAsync(d => d.Phone == phone, cancellationToken);
    }
}