using AutoMapper;
using ClinicManagementSystem.Application.DTOs.Patients;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Application.Interfaces.Services;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public PatientService(
        IPatientRepository patientRepository,
        IMapper mapper)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var patients = await _patientRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<PatientDto>>(patients);
    }

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);
        return patient is null ? null : _mapper.Map<PatientDto>(patient);
    }

    public async Task<PatientDto?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default)
    {
        phone = phone.Trim();

        var patient = await _patientRepository.FirstOrDefaultAsync(p => p.Phone == phone, cancellationToken);

        return patient is null ? null : _mapper.Map<PatientDto>(patient);
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken cancellationToken = default)
    {
        await ValidatePatientAsync(dto.Phone, dto.DateOfBirth, null, cancellationToken);
        var patient = _mapper.Map<Patient>(dto);
        var createdPatient = await _patientRepository.AddAsync(patient, cancellationToken);
        return _mapper.Map<PatientDto>(createdPatient);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);

        if (patient is null)
            return false;

        await ValidatePatientAsync(dto.Phone, dto.DateOfBirth, id, cancellationToken);
        _mapper.Map(dto, patient);
        await _patientRepository.UpdateAsync(patient, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);

        if (patient is null)
            return false;

        await _patientRepository.DeleteAsync(patient, cancellationToken);
        return true;
    }

    private async Task ValidatePatientAsync(string phone, DateOnly? dateOfBirth, int? excludeId, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (!dateOfBirth.HasValue || dateOfBirth.Value > today)
        {
            throw new InvalidDateOfBirthException();
        }

        phone = phone.Trim();

        if (await _patientRepository.AnyAsync(p => p.Phone == phone && (excludeId == null || p.Id != excludeId), cancellationToken))
        {
            throw new DuplicatePatientPhoneException();
        }
    }
}