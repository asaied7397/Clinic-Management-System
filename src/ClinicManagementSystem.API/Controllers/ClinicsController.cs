using ClinicManagementSystem.API.Controllers.Base;
using ClinicManagementSystem.Application.DTOs.Clinics;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

public class ClinicsController : ApplicationController
{
    private readonly IClinicService _clinicService;
    public ClinicsController(IClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken cancellationToken)
    {
        var clinics = await _clinicService.GetAllAsync(cancellationToken);
        return Ok(clinics);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var clinic = await _clinicService.GetByIdAsync(id, cancellationToken);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    [HttpPost]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var clinic = await _clinicService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }
        catch (DuplicateClinicNameException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _clinicService.UpdateAsync(id, dto, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (DuplicateClinicNameException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken cancellationToken)
    {
        var updated = await _clinicService.ChangeStatusAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _clinicService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (ClinicHasDoctorsException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}