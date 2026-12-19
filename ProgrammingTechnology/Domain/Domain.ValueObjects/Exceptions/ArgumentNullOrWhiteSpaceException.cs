namespace Domain.ValueObjects.Exceptions;

public sealed class ArgumentNullOrWhiteSpaceException(string paramName)
    : ArgumentException("Строка не может быть пустой или состоять только из пробелов.", paramName);
