using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Interfaces.Repositories;

public interface IPacienteRepository : IGenericRepository<Patient>
{
    Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default);
}
