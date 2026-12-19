using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public sealed class Quantity(int value) : ValueObject<int>(new QuantityValidator(), value);
