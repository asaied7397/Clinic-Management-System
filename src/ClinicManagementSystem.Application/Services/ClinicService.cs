using ClinicManagementSystem.Application.DTOs.Clinics;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Application.Interfaces.Services;
using ClinicManagementSystem.Domain.Entities;
using AutoMapper;

namespace ClinicManagementSystem.Application.Services;

public class ClinicService : IClinicService
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IMapper _mapper;

    public ClinicService(IClinicRepository clinicRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
    }

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);
        return clinic is null ? null : _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken cancellationToken = default)
    {
        var name = dto.Name.Trim();
        if (await _clinicRepository.AnyAsync(c => c.Name == name, cancellationToken))
        {
            throw new DuplicateClinicNameException(name);
        }

        var clinic = _mapper.Map<Clinic>(dto);
        var createdClinic = await _clinicRepository.AddAsync(clinic, cancellationToken);
        return _mapper.Map<ClinicDto>(createdClinic);
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken cancellationToken = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, cancellationToken);
        if (clinic is null)
            return false;

        var name = dto.Name.Trim();

        if (await _clinicRepository.AnyAsync(c => c.Name == name && c.Id != id, cancellationToken))
        {
            throw new DuplicateClinicNameException(name);
        }

        _mapper.Map(dto, clinic);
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

        if (await _clinicRepository.HasDoctorsAsync(id, cancellationToken))
        {
            throw new ClinicHasDoctorsException(id);
        }

        await _clinicRepository.DeleteAsync(clinic, cancellationToken);

        return true;
    }
}