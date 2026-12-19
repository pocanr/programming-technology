using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public sealed class Name(string value) : ValueObject<string>(new NameValidator(), value?.Trim() ?? string.Empty);
