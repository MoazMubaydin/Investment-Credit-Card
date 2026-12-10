using InvestmentCreditCard.Domain.Enums;
using InvestmentCreditCard.Domain.Exceptions;

namespace InvestmentCreditCard.Domain.Entities;

public sealed class Portfolio
{
    private readonly List<Lien> _liens = new();

    private Portfolio()
    {
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public PortfolioType PortfolioType { get; private set; }
    public decimal TotalValue { get; private set; }
    public bool IsFrozen { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<Lien> Liens
    {
        get
        {
            return _liens.AsReadOnly();
        }
    }

    public decimal LienAmount
    {
        get
        {
            return _liens.Where(l => l.IsActive).Sum(l => l.Amount);
        }
    }

    public decimal AvailableValue
    {
        get
        {
            return TotalValue - LienAmount;
        }
    }

    public static Portfolio Create(Guid id, Guid customerId, PortfolioType portfolioType, decimal totalValue, DateTime utcNow)
    {
        return new()
        {
            Id = id,
            CustomerId = customerId,
            PortfolioType = portfolioType,
            TotalValue = totalValue,
            CreatedAt = utcNow
        };
    }

    public Lien PlaceLien(Guid creditCardId, decimal amount, DateTime utcNow)
    {
        Guard.Positive(amount, "Lien amount");
        EnsureNotFrozen();

        if (amount > AvailableValue)
        {
            throw new DomainException(
                DomainErrors.InsufficientAvailableValue,
                $"Lien amount of {amount:N2} exceeds the portfolio's available value of {AvailableValue:N2}.");
        }

        if (LienAmount + amount > TotalValue)
        {
            throw new DomainException(
                DomainErrors.LiensExceedPortfolioValue,
                "The total of liens cannot exceed the portfolio value.");
        }

        var lien = Lien.Create(Id, creditCardId, amount, utcNow);
        _liens.Add(lien);
        return lien;
    }

    public void Redeem(decimal amount)
    {
        Guard.Positive(amount, "Redemption amount");
        EnsureNotFrozen();

        if (amount > AvailableValue)
        {
            throw new DomainException(
                DomainErrors.InsufficientAvailableValue,
                $"Redemption of {amount:N2} exceeds the available (non-liened) value of {AvailableValue:N2}. Liened value cannot be redeemed.");
        }

        TotalValue -= amount;
    }

    public void Freeze()
    {
        IsFrozen = true;
    }

    internal Lien ReleaseLienFor(CreditCard card)
    {
        var lien = _liens.Single(l => l.Id == card.LienId);
        lien.Release(card);
        return lien;
    }

    private void EnsureNotFrozen()
    {
        if (IsFrozen)
        {
            throw new DomainException(DomainErrors.PortfolioFrozen, "The portfolio is frozen.");
        }
    }
}
