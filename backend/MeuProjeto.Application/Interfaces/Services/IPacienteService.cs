using MeuProjeto.Application.DTOs.Pacientes;

namespace MeuProjeto.Application.Interfaces.Services;

public interface IPacienteService
{
    Task<IReadOnlyList<PacienteDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PacienteDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PacienteDto> CreateAsync(CreatePacienteDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdatePacienteDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
