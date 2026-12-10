using InvestmentCreditCard.Domain.Exceptions;

namespace InvestmentCreditCard.Domain.ValueObjects;

public sealed record CardNumber
{
    public const int Length = 16;
    private const int VisibleDigits = 4;

    private CardNumber(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public string Masked
    {
        get
        {
            return $"**** **** **** {Value[^VisibleDigits..]}";
        }
    }

    public static CardNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != Length || !value.All(char.IsAsciiDigit))
        {
            throw new DomainException(DomainErrors.InvalidCardNumber, $"Card number must be exactly {Length} digits.");
        }

        return new CardNumber(value);
    }

    public override string ToString()
    {
        return Masked;
    }
}
