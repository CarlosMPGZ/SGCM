using Microsoft.AspNetCore.Mvc;
using SGCM.Application.Services;
using SGCM.Domain.Entities;

namespace SGCM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _service;

    public AppointmentsController(AppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Appointment>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Appointment>> GetById(int id)
    {
        var appointment = await _service.GetByIdAsync(id);

        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }
}