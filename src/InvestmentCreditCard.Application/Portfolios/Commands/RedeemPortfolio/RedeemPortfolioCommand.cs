using InvestmentCreditCard.Application.Portfolios.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.Portfolios.Commands.RedeemPortfolio;

public sealed record RedeemPortfolioCommand(Guid PortfolioId, decimal Amount) : IRequest<RedeemPortfolioResult>;
