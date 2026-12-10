using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Application.Liens.DTOs;

namespace InvestmentCreditCard.Application.Portfolios.DTOs;

public sealed record PortfolioDetailsDto(
    PortfolioSummaryDto Portfolio,
    IReadOnlyList<LienDto> Liens,
    IReadOnlyList<CreditCardSummaryDto> CreditCards);
