using InvestmentCreditCard.Application.Portfolios.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolios;

public sealed record GetPortfoliosQuery(Guid? CustomerId) : IRequest<IReadOnlyList<PortfolioSummaryDto>>;
