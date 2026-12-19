using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public sealed class NameValidator : IValidator<string>
{
    public const int MaxLength = 100;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(Name));

        if (value.Length > MaxLength)
            throw new ArgumentLongValueException(nameof(Name), value, MaxLength);
    }
}
