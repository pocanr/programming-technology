namespace Domain.ValueObjects.Exceptions;

public sealed class PriceOutOfRangeException(decimal value, decimal minPrice, decimal maxPrice)
    : ArgumentOutOfRangeException(nameof(Price), value, $"Цена должна быть от {minPrice} до {maxPrice} руб.")
{
    public decimal MinPrice { get; } = minPrice;
    public decimal MaxPrice { get; } = maxPrice;
}
