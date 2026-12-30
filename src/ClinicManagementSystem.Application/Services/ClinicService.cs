using ClinicManagementSystem.Application.DTOs.Clinics;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Application.Interfaces.Services;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Services;

public class ClinicService : IClinicService
{
    private readonly IClinicRepository _clinicRepository;

    public ClinicService(IClinicRepository clinicRepository)
    {
        _clinicRepository = clinicRepository;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(cancellationToken);
        return clinics.Select(ToDto).ToList();
    }

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);
        return clinic is null ? null : ToDto(clinic);
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken cancellationToken = default)
    {
        var name = dto.Name.Trim();
        if (await _clinicRepository.ExistsByNameAsync(name, cancellationToken: cancellationToken))
        {
            throw new DuplicateClinicNameException(name);
        }

        var clinic = new Clinic
        {
            Name = name,
            Specialty = dto.Specialty.Trim(),
            Location = dto.Location.Trim(),
            Phone = dto.Phone.Trim(),
            IsActive = true
        };

        var createdClinic = await _clinicRepository.AddAsync(clinic, cancellationToken);
        return ToDto(createdClinic);
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken cancellationToken = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);
        if (clinic is null)
            return false;

        var name = dto.Name.Trim();

        if (await _clinicRepository.ExistsByNameAsync(name, id, cancellationToken))
        {
            throw new DuplicateClinicNameException(name);
        }

        clinic.Name = name;
        clinic.Specialty = dto.Specialty.Trim();
        clinic.Location = dto.Location.Trim();
        clinic.Phone = dto.Phone.Trim();

        await _clinicRepository.UpdateAsync(clinic, cancellationToken);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.IsActive is not bool isActive)
            throw new ArgumentException("Clinic status is required.");

        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);

        if (clinic is null)
            return false;

        clinic.IsActive = isActive;

        await _clinicRepository.UpdateAsync(clinic, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);

        if (clinic is null)
            return false;

        await _clinicRepository.DeleteAsync(clinic, cancellationToken);
        return true;
    }

    private static ClinicDto ToDto(Clinic clinic)
    {
        return new ClinicDto
        {
            Id = clinic.Id,
            Name = clinic.Name,
            Specialty = clinic.Specialty,
            Location = clinic.Location,
            Phone = clinic.Phone,
            IsActive = clinic.IsActive
        };
    }
}