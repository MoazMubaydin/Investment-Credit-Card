using InvestmentCreditCard.Domain.Enums;
using InvestmentCreditCard.Domain.Exceptions;

namespace InvestmentCreditCard.Domain.Entities;

public sealed class Lien
{
    private Lien()
    {
    }

    public Guid Id { get; private set; }
    public Guid PortfolioId { get; private set; }
    public Guid CreditCardId { get; private set; }
    public decimal Amount { get; private set; }
    public LienStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsActive
    {
        get
        {
            return Status == LienStatus.Active;
        }
    }

    internal static Lien Create(Guid portfolioId, Guid creditCardId, decimal amount, DateTime utcNow)
    {
        return new()
        {
            Id = Guid.NewGuid(),
            PortfolioId = portfolioId,
            CreditCardId = creditCardId,
            Amount = amount,
            Status = LienStatus.Active,
            CreatedAt = utcNow
        };
    }

    internal void Release(CreditCard card)
    {
        if (card.Status != CreditCardStatus.Closed)
        {
            throw new DomainException(
                DomainErrors.LienReleaseRequiresClosedCard,
                "A lien can only be released after its credit card has been closed.");
        }

        Status = LienStatus.Released;
    }
}
