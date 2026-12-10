using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.CreditCards.Queries.GetCreditCards;

public sealed class GetCreditCardsQueryHandler : IRequestHandler<GetCreditCardsQuery, IReadOnlyList<CreditCardSummaryDto>>
{
    private readonly IReadDbContext _db;

    public GetCreditCardsQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CreditCardSummaryDto>> Handle(GetCreditCardsQuery request, CancellationToken cancellationToken)
    {
        var portfolios = _db.Portfolios.AsQueryable();
        if (request.CustomerId is { } customerId)
        {
            portfolios = portfolios.Where(p => p.CustomerId == customerId);
        }

        var rows = await _db.CreditCards
            .Join(portfolios, c => c.PortfolioId, p => p.Id, (c, p) => new { Card = c, Portfolio = p })
            .ToListAsync(cancellationToken);

        return rows
            .OrderByDescending(r => r.Card.CreatedAt)
            .Select(r => CreditCardSummaryDto.From(r.Card, r.Portfolio))
            .ToList();
    }
}
