using ClinicManagementSystem.API.Controllers.Base;
using ClinicManagementSystem.Application.DTOs.Doctors;
using ClinicManagementSystem.Application.Exceptions;
using ClinicManagementSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers;

public class DoctorsController : ApplicationController
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken cancellationToken)
    {
        var doctors = await _doctorService.GetAllAsync(cancellationToken);
        return Ok(doctors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var doctor = await _doctorService.GetByIdAsync(id, cancellationToken);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _doctorService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }
        catch (DuplicateDoctorException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ClinicNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _doctorService.UpdateAsync(id, dto, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (DuplicateDoctorException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ClinicNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _doctorService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}