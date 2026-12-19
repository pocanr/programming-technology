namespace CartService.Domain.Exceptions;

public sealed class InsufficientStockException(Guid productId, long requested, int available)
    : InvalidOperationException($"Запрошено {requested} шт., на складе только {available} шт.")
{
    public Guid ProductId { get; } = productId;
    public long Requested { get; } = requested;
    public int Available { get; } = available;
}
