using Domain.Base;
using Domain.ValueObjects;

namespace CartService.Domain;

public sealed class CartItem : Entity<(Guid CartId, Guid ProductId)>
{
    public Guid CartId => Id.CartId;
    public Guid ProductId => Id.ProductId;
    public Quantity Quantity { get; private set; }

    internal CartItem(Guid cartId, Guid productId, Quantity quantity) : base((cartId, productId))
    {
        Quantity = quantity;
    }

    internal void SetQuantity(Quantity quantity) => Quantity = quantity;

    public decimal Subtotal(Price price)
    {
        ArgumentNullException.ThrowIfNull(price);
        return price.Value * Quantity.Value;
    }
}
