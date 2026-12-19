using Domain.Base;
using Domain.ValueObjects;

namespace CatalogService.Domain;

public sealed class Category(Guid id, Name name) : Entity<Guid>(id)
{
    private readonly List<Product> _products = [];

    public Name Name { get; } = name ?? throw new ArgumentNullException(nameof(name));
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    public Product CreateProduct(Name name, Description description, Price price, Stock stock)
    {
        var product = new Product(Guid.NewGuid(), this, name, description, price, stock);
        _products.Add(product);
        return product;
    }

    public IEnumerable<Product> FindProducts(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string query = name.Trim();
        return _products.Where(product => product.Name.Value.Contains(query, StringComparison.OrdinalIgnoreCase));
    }
}
