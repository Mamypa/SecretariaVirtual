using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MeuProjeto.Application.DTOs.Pacientes;
using MeuProjeto.Application.Interfaces.Services;

namespace MeuProjeto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _pacienteService;

    public PacientesController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PacienteDto>>> GetAll(CancellationToken cancellationToken)
    {
        var pacientes = await _pacienteService.GetAllAsync(cancellationToken);
        return Ok(pacientes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PacienteDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var paciente = await _pacienteService.GetByIdAsync(id, cancellationToken);
        return paciente is null ? NotFound() : Ok(paciente);
    }

    [HttpPost]
    public async Task<ActionResult<PacienteDto>> Create(CreatePacienteDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var created = await _pacienteService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdatePacienteDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _pacienteService.UpdateAsync(id, dto, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _pacienteService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
