using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Infrastructure.Persistence;
using MeuProjeto.Infrastructure.Repositories;

namespace MeuProjeto.Infrastructure.UnitOfWork;

public class AppUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IProductRepository? _productRepository;

    public AppUnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products => _productRepository ??= new ProductRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
