using InvestmentCreditCard.Domain.Enums;
using InvestmentCreditCard.Domain.Exceptions;
using InvestmentCreditCard.Domain.ValueObjects;

namespace InvestmentCreditCard.Domain.Entities;

public sealed class CreditCard
{
    private readonly List<CardTransaction> _transactions = new();

    private CreditCard()
    {
        CardNumber = null!;
    }

    public Guid Id { get; private set; }
    public CardNumber CardNumber { get; private set; }
    public Guid PortfolioId { get; private set; }
    public Guid LienId { get; private set; }
    public decimal CreditLimit { get; private set; }
    public decimal UtilizedAmount { get; private set; }
    public CreditCardStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public DateTime? FullyUtilizedAt { get; private set; }

    public IReadOnlyCollection<CardTransaction> Transactions
    {
        get
        {
            return _transactions.AsReadOnly();
        }
    }

    public decimal RemainingCredit
    {
        get
        {
            return CreditLimit - UtilizedAmount;
        }
    }

    public bool IsAtRisk
    {
        get
        {
            return Status == CreditCardStatus.Active && UtilizedAmount == CreditLimit;
        }
    }

    internal static CreditCard Issue(Guid id, Lien lien, CardNumber cardNumber, decimal creditLimit, DateTime utcNow)
    {
        if (creditLimit > lien.Amount)
        {
            throw new DomainException(DomainErrors.InvalidArgument, "Credit limit cannot exceed the lien amount.");
        }

        return new CreditCard
        {
            Id = id,
            CardNumber = cardNumber,
            PortfolioId = lien.PortfolioId,
            LienId = lien.Id,
            CreditLimit = creditLimit,
            Status = CreditCardStatus.Active,
            CreatedAt = utcNow
        };
    }

    public CardTransaction UseCredit(decimal amount, DateTime utcNow)
    {
        Guard.Positive(amount, "Usage amount");

        if (Status != CreditCardStatus.Active)
        {
            throw new DomainException(DomainErrors.CardNotActive, $"The card is {Status} and cannot be used.");
        }

        if (amount > RemainingCredit)
        {
            throw new DomainException(
                DomainErrors.CreditLimitExceeded,
                $"Usage of {amount:N2} exceeds the remaining credit of {RemainingCredit:N2}.");
        }

        UtilizedAmount += amount;
        if (UtilizedAmount == CreditLimit)
        {
            FullyUtilizedAt = utcNow;
        }

        var transaction = CardTransaction.Create(Id, amount, UtilizedAmount, utcNow);
        _transactions.Add(transaction);
        return transaction;
    }

    public bool IsEligibleForDelinquency(TimeSpan threshold, DateTime utcNow)
    {
        return IsAtRisk && FullyUtilizedAt is { } since && utcNow - since >= threshold;
    }

    public void MarkDelinquent(Portfolio portfolio)
    {
        Status = CreditCardStatus.Delinquent;
        portfolio.Freeze();
    }

    public Lien Close(Portfolio portfolio)
    {
        if (Status == CreditCardStatus.Closed)
        {
            throw new DomainException(DomainErrors.CardAlreadyClosed, "The card is already closed.");
        }

        Status = CreditCardStatus.Closed;
        return portfolio.ReleaseLienFor(this);
    }
}
