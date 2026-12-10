using InvestmentCreditCard.Domain.Enums;

namespace InvestmentCreditCard.Application.CreditCards.DTOs;

public sealed record IssueCreditCardResult(Guid CreditCardId, Guid LienId, string MaskedCardNumber, decimal CreditLimit);

public sealed record UseCreditCardResult(Guid CreditCardId, decimal Amount, decimal UtilizedAmount, decimal RemainingCredit, bool IsAtRisk);

public sealed record CloseCreditCardResult(Guid CreditCardId, CreditCardStatus Status, Guid ReleasedLienId, decimal PortfolioAvailableValue);
