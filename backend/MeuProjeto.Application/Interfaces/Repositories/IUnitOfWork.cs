namespace MeuProjeto.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IPacienteRepository Pacientes { get; }
    IAgendamentoRepository Agendamentos { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
