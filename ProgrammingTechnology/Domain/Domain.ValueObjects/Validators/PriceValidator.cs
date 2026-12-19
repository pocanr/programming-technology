using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public sealed class PriceValidator : IValidator<decimal>
{
    public const decimal MinPrice = 0.01m;
    public const decimal MaxPrice = 9_999_999_999.99m;

    public void Validate(decimal value)
    {
        if (value is < MinPrice or > MaxPrice)
            throw new PriceOutOfRangeException(value, MinPrice, MaxPrice);

        if (decimal.Round(value, 2) != value)
            throw new InvalidPricePrecisionException(value);
    }
}
