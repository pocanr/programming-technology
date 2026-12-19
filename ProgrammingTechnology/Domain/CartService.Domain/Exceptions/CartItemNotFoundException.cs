namespace CartService.Domain.Exceptions;

public sealed class CartItemNotFoundException(Guid productId)
    : KeyNotFoundException($"Товара с идентификатором {productId} нет в корзине.")
{
    public Guid ProductId { get; } = productId;
}
