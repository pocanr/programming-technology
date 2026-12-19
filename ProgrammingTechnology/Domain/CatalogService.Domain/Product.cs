using System.Diagnostics.CodeAnalysis;
using Domain.Base;
using Domain.ValueObjects;

namespace CatalogService.Domain;

public sealed class Product : Entity<Guid>
{
    public Category Category { get; }
    public Name Name { get; private set; }
    public Description Description { get; private set; }
    public Price Price { get; private set; }
    public Stock Stock { get; private set; }

    internal Product(Guid id, Category category, Name name, Description description, Price price, Stock stock)
        : base(id)
    {
        Category = category ?? throw new ArgumentNullException(nameof(category));
        ChangeDetails(name, description, price, stock);
    }

    [MemberNotNull(nameof(Name), nameof(Description), nameof(Price), nameof(Stock))]
    public void ChangeDetails(Name name, Description description, Price price, Stock stock)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(price);
        ArgumentNullException.ThrowIfNull(stock);

        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }
}
