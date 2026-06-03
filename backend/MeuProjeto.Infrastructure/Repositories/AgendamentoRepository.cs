using Microsoft.EntityFrameworkCore;
using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Infrastructure.Persistence;

namespace MeuProjeto.Infrastructure.Repositories;

public class AgendamentoRepository : GenericRepository<Agendamento>, IAgendamentoRepository
{
    public AgendamentoRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Agendamento>> ListByPacienteIdAsync(Guid pacienteId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking()
            .Where(x => x.PacienteId == pacienteId)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsConflictAsync(
        byte diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        Guid? ignoreId = null,
        CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(x =>
            x.Ativo &&
            x.DiaSemana == diaSemana &&
            (!ignoreId.HasValue || x.Id != ignoreId.Value) &&
            x.HoraInicio < horaFim &&
            horaInicio < x.HoraFim,
            cancellationToken);
    }
}
