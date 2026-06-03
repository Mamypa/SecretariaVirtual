using MeuProjeto.Application.DTOs.Agendamentos;

namespace MeuProjeto.Application.Interfaces.Services;

public interface IAgendamentoService
{
    Task<IReadOnlyList<AgendamentoDto>> GetAllAsync(Guid? pacienteId = null, CancellationToken cancellationToken = default);
    Task<AgendamentoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AgendamentoDto> CreateAsync(CreateAgendamentoDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateAgendamentoDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
