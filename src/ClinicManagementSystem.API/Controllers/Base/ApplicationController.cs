using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.API.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
public abstract class ApplicationController : ControllerBase
{
}