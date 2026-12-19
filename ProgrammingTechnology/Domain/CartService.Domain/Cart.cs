using CartService.Domain.Exceptions;
using Domain.Base;
using Domain.ValueObjects;

namespace CartService.Domain;

public sealed class Cart : Entity<Guid>
{
    private readonly List<CartItem> _items = [];

    public Guid CustomerId { get; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    public Cart(Guid id, Guid customerId) : base(id)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(customerId, Guid.Empty);
        CustomerId = customerId;
    }

    public void Add(Guid productId, Quantity quantity, Stock stock)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(productId, Guid.Empty);
        ArgumentNullException.ThrowIfNull(quantity);

        var item = _items.Find(i => i.ProductId == productId);
        long total = (long)(item?.Quantity.Value ?? 0) + quantity.Value;
        CheckStock(productId, total, stock);

        if (item is null)
            _items.Add(new CartItem(Id, productId, quantity));
        else
            item.SetQuantity(new Quantity((int)total));
    }

    public void ChangeQuantity(Guid productId, Quantity quantity, Stock stock)
    {
        ArgumentNullException.ThrowIfNull(quantity);
        var item = FindItem(productId);
        CheckStock(productId, quantity.Value, stock);
        item.SetQuantity(quantity);
    }

    public decimal Total(Func<Guid, Price> getCurrentPrice)
    {
        ArgumentNullException.ThrowIfNull(getCurrentPrice);
        return _items.Sum(item => item.Subtotal(getCurrentPrice(item.ProductId)));
    }

    public void Remove(Guid productId) => _items.Remove(FindItem(productId));

    public void Clear() => _items.Clear();

    private CartItem FindItem(Guid productId) =>
        _items.Find(i => i.ProductId == productId) ?? throw new CartItemNotFoundException(productId);

    private static void CheckStock(Guid productId, long quantity, Stock stock)
    {
        ArgumentNullException.ThrowIfNull(stock);
        if (quantity > stock.Value)
            throw new InsufficientStockException(productId, quantity, stock.Value);
    }
}
