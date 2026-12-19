using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public sealed class Stock(int value) : ValueObject<int>(new StockValidator(), value);
