using InvestmentCreditCard.Application.Liens.DTOs;
using InvestmentCreditCard.Application.Portfolios.DTOs;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;

namespace InvestmentCreditCard.Application.CreditCards.DTOs;

public sealed record CreditCardDetailsDto(
    Guid Id,
    string MaskedCardNumber,
    decimal CreditLimit,
    decimal UtilizedAmount,
    decimal RemainingCredit,
    CreditCardStatus Status,
    bool IsAtRisk,
    DateTime? FullyUtilizedAt,
    DateTime CreatedAt,
    PortfolioSummaryDto Portfolio,
    LienDto Lien)
{
    public static CreditCardDetailsDto From(CreditCard card, Portfolio portfolio, string customerName)
    {
        return new(card.Id, card.CardNumber.Masked, card.CreditLimit, card.UtilizedAmount, card.RemainingCredit, card.Status,
                card.IsAtRisk, card.FullyUtilizedAt, card.CreatedAt, PortfolioSummaryDto.From(portfolio, customerName),
                LienDto.From(portfolio.Liens.Single(l => l.Id == card.LienId)));
    }
}
