namespace InvestmentCreditCard.Application.Portfolios.DTOs;

public sealed record RedeemPortfolioResult(
    Guid PortfolioId,
    decimal RedeemedAmount,
    decimal TotalValue,
    decimal LienAmount,
    decimal AvailableValue);
