using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MeuProjeto.Application.DTOs.Agendamentos;
using MeuProjeto.Application.Interfaces.Services;

namespace MeuProjeto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoService _agendamentoService;

    public AgendamentosController(IAgendamentoService agendamentoService)
    {
        _agendamentoService = agendamentoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AgendamentoDto>>> GetAll([FromQuery] Guid? pacienteId, CancellationToken cancellationToken)
    {
        var agendamentos = await _agendamentoService.GetAllAsync(pacienteId, cancellationToken);
        return Ok(agendamentos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AgendamentoDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var agendamento = await _agendamentoService.GetByIdAsync(id, cancellationToken);
        return agendamento is null ? NotFound() : Ok(agendamento);
    }

    [HttpPost]
    public async Task<ActionResult<AgendamentoDto>> Create(CreateAgendamentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var created = await _agendamentoService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateAgendamentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _agendamentoService.UpdateAsync(id, dto, cancellationToken);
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
        var deleted = await _agendamentoService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
