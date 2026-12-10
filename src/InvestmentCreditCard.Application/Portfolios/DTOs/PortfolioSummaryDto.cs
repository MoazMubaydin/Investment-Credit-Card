using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;

namespace InvestmentCreditCard.Application.Portfolios.DTOs;

public sealed record PortfolioSummaryDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    PortfolioType PortfolioType,
    decimal TotalValue,
    decimal LienAmount,
    decimal AvailableValue,
    bool IsFrozen)
{
    public static PortfolioSummaryDto From(Portfolio portfolio, string customerName)
    {
        return new(portfolio.Id, portfolio.CustomerId, customerName, portfolio.PortfolioType, portfolio.TotalValue,
                portfolio.LienAmount, portfolio.AvailableValue, portfolio.IsFrozen);
    }
}
