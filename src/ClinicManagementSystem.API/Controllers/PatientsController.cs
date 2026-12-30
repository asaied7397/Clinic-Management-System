using System.ComponentModel.DataAnnotations;
using ClinicManagementSystem.API.Controllers.Base;
using ClinicManagementSystem.Application.DTOs.Patients;
using ClinicManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

public class PatientsController : ApplicationController
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken cancellationToken)
    {
        var patients = await _patientService.GetAllAsync(cancellationToken);
        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var patient = await _patientService.GetByIdAsync(id, cancellationToken);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet("by-phone")]
    public async Task<ActionResult<PatientDto>> GetByPhone([FromQuery, Required, Phone, StringLength(20)] string phone, CancellationToken cancellationToken)
    {
        var patient = await _patientService.GetByPhoneAsync(phone, cancellationToken);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken cancellationToken)
    {
        var patient = await _patientService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken cancellationToken)
    {
        var updated = await _patientService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _patientService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}