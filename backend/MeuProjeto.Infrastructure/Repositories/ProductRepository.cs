using Microsoft.EntityFrameworkCore;
using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Infrastructure.Persistence;

namespace MeuProjeto.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(x => x.Name == name, cancellationToken);
    }
}
