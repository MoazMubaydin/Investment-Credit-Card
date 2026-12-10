using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;

namespace InvestmentCreditCard.Application.CreditCards.DTOs;

public sealed record CreditCardSummaryDto(
    Guid Id,
    string MaskedCardNumber,
    Guid PortfolioId,
    PortfolioType PortfolioType,
    decimal CreditLimit,
    decimal UtilizedAmount,
    decimal RemainingCredit,
    CreditCardStatus Status,
    bool IsAtRisk)
{
    public static CreditCardSummaryDto From(CreditCard card, Portfolio portfolio)
    {
        return new(card.Id, card.CardNumber.Masked, card.PortfolioId, portfolio.PortfolioType, card.CreditLimit,
                card.UtilizedAmount, card.RemainingCredit, card.Status, card.IsAtRisk);
    }
}
