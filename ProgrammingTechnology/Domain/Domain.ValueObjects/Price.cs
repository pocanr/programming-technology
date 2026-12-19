using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public sealed class Price(decimal value) : ValueObject<decimal>(new PriceValidator(), value);
