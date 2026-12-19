namespace Domain.ValueObjects.Exceptions;

public sealed class ValidatorNullException(string paramName)
    : ArgumentNullException(paramName, "Необходимо указать валидатор.");
