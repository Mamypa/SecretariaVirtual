using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Interfaces.Repositories;

public interface IAgendamentoRepository : IGenericRepository<Agendamento>
{
    Task<IReadOnlyList<Agendamento>> ListByPacienteIdAsync(Guid pacienteId, CancellationToken cancellationToken = default);
    Task<bool> ExistsConflictAsync(
        byte diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        Guid? ignoreId = null,
        CancellationToken cancellationToken = default);
}
