namespace Domain.ValueObjects.Exceptions;

public sealed class InvalidQuantityException(int value)
    : ArgumentOutOfRangeException(nameof(Quantity), value, "Количество товара должно быть положительным.");
