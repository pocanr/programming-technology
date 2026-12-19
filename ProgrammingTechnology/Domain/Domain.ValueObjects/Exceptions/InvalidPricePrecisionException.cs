namespace Domain.ValueObjects.Exceptions;

public sealed class InvalidPricePrecisionException(decimal value)
    : ArgumentException($"Цена {value} должна быть указана с точностью до копейки.", nameof(Price))
{
    public decimal Value { get; } = value;
}
