using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Interfaces.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
