using AutoMapper;
using ClinicManagementSystem.Application.DTOs.Doctors;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Application.Interfaces.Services;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IClinicRepository _clinicRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IClinicRepository clinicRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _clinicRepository = clinicRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var doctors = await _doctorRepository.GetAllWithClinicAsync(cancellationToken);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, cancellationToken);
        return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken cancellationToken = default)
    {
        var clinic = await ValidateDoctorAsync(dto.Email, dto.Phone, dto.ClinicId, null, cancellationToken);
        var doctor = _mapper.Map<Doctor>(dto);
        doctor.Clinic = clinic;
        var createdDoctor = await _doctorRepository.AddAsync(doctor, cancellationToken);
        return _mapper.Map<DoctorDto>(createdDoctor);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, cancellationToken);
        if (doctor is null)
            return false;

        var clinic = await ValidateDoctorAsync(dto.Email, dto.Phone, dto.ClinicId, id, cancellationToken);
        _mapper.Map(dto, doctor);
        doctor.Clinic = clinic;
        await _doctorRepository.UpdateAsync(doctor, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, cancellationToken);
        if (doctor is null)
            return false;
        await _doctorRepository.DeleteAsync(doctor, cancellationToken);
        return true;
    }

    private async Task<Clinic> ValidateDoctorAsync(string email, string phone, int clinicId, int? excludeId, CancellationToken cancellationToken)
    {
        var clinic = await _clinicRepository.GetByIdAsync(clinicId, cancellationToken);

        if (clinic is null)
            throw new ClinicNotFoundException(clinicId);

        email = email.Trim();
        phone = phone.Trim();

        if (await _doctorRepository.AnyAsync(d => d.Email == email && (excludeId == null || d.Id != excludeId), cancellationToken))
        {
            throw new DuplicateDoctorException("email");
        }

        if (await _doctorRepository.AnyAsync(d => d.Phone == phone && (excludeId == null || d.Id != excludeId), cancellationToken))
        {
            throw new DuplicateDoctorException("phone");
        }

        return clinic;
    }
}