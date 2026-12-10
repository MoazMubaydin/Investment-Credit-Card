using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Application.Liens.DTOs;
using InvestmentCreditCard.Application.Portfolios.DTOs;
using InvestmentCreditCard.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolioById;

public sealed class GetPortfolioByIdQueryHandler : IRequestHandler<GetPortfolioByIdQuery, PortfolioDetailsDto>
{
    private readonly IReadDbContext _db;

    public GetPortfolioByIdQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<PortfolioDetailsDto> Handle(GetPortfolioByIdQuery request, CancellationToken cancellationToken)
    {
        var portfolio = await _db.Portfolios.Include(p => p.Liens)
            .SingleOrDefaultAsync(p => p.Id == request.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), request.PortfolioId);

        var customerName = await _db.Customers
            .Where(c => c.Id == portfolio.CustomerId)
            .Select(c => c.Name)
            .SingleOrDefaultAsync(cancellationToken) ?? string.Empty;

        var cards = await _db.CreditCards
            .Where(c => c.PortfolioId == portfolio.Id)
            .ToListAsync(cancellationToken);

        return new PortfolioDetailsDto(
            PortfolioSummaryDto.From(portfolio, customerName),
            portfolio.Liens.OrderByDescending(l => l.CreatedAt).Select(LienDto.From).ToList(),
            cards.OrderByDescending(c => c.CreatedAt).Select(c => CreditCardSummaryDto.From(c, portfolio)).ToList());
    }
}
