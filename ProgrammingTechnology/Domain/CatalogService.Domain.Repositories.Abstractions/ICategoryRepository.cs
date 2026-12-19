using Domain.Base;

namespace CatalogService.Domain.Repositories.Abstractions;

public interface ICategoryRepository : IRepository<Category, Guid>
{
    Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken);
}
