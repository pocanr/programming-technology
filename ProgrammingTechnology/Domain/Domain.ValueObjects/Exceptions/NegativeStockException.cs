namespace Domain.ValueObjects.Exceptions;

public sealed class NegativeStockException(int value)
    : ArgumentOutOfRangeException(nameof(Stock), value, "Остаток товара не может быть отрицательным.");
