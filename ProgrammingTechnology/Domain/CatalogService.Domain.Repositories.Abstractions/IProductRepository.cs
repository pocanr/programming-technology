using Domain.Base;

namespace CatalogService.Domain.Repositories.Abstractions;

public interface IProductRepository : IRepository<Product, Guid>
{
    Task<IEnumerable<Product>> FindAsync(string? name, Guid? categoryId, CancellationToken cancellationToken);
}
