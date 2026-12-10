using InvestmentCreditCard.Application.Portfolios.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolioById;

public sealed record GetPortfolioByIdQuery(Guid PortfolioId) : IRequest<PortfolioDetailsDto>;
