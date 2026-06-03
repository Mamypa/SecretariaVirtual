using Microsoft.EntityFrameworkCore;
using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Infrastructure.Persistence;

namespace MeuProjeto.Infrastructure.Repositories;

public class PacienteRepository : GenericRepository<Patient>, IPacienteRepository
{
    public PacienteRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(x => x.Cpf == cpf, cancellationToken);
    }
}
