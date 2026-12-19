namespace Domain.ValueObjects.Exceptions;

public sealed class ArgumentLongValueException(string paramName, string value, int maxLength)
    : ArgumentException($"Длина строки {value.Length} превышает допустимую длину {maxLength}.", paramName)
{
    public string Value { get; } = value;
    public int MaxLength { get; } = maxLength;
}
