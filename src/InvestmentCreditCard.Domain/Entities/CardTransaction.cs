namespace InvestmentCreditCard.Domain.Entities;

public sealed class CardTransaction
{
    private CardTransaction()
    {
    }

    public Guid Id { get; private set; }
    public Guid CreditCardId { get; private set; }
    public decimal Amount { get; private set; }
    public decimal UtilizedAmountAfter { get; private set; }
    public DateTime CreatedAt { get; private set; }

    internal static CardTransaction Create(Guid creditCardId, decimal amount, decimal utilizedAmountAfter, DateTime utcNow)
    {
        return new()
        {
            Id = Guid.NewGuid(),
            CreditCardId = creditCardId,
            Amount = amount,
            UtilizedAmountAfter = utilizedAmountAfter,
            CreatedAt = utcNow
        };
    }
}
