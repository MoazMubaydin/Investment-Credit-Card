using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.Portfolios.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolios;

public sealed class GetPortfoliosQueryHandler : IRequestHandler<GetPortfoliosQuery, IReadOnlyList<PortfolioSummaryDto>>
{
    private readonly IReadDbContext _db;

    public GetPortfoliosQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PortfolioSummaryDto>> Handle(GetPortfoliosQuery request, CancellationToken cancellationToken)
    {
        var portfolios = _db.Portfolios.Include(p => p.Liens).AsQueryable();
        if (request.CustomerId is { } customerId)
        {
            portfolios = portfolios.Where(p => p.CustomerId == customerId);
        }

        var rows = await portfolios
            .Join(_db.Customers, p => p.CustomerId, c => c.Id, (p, c) => new { Portfolio = p, CustomerName = c.Name })
            .ToListAsync(cancellationToken);

        return rows
            .OrderBy(r => r.CustomerName)
            .ThenBy(r => r.Portfolio.PortfolioType)
            .ThenByDescending(r => r.Portfolio.TotalValue)
            .Select(r => PortfolioSummaryDto.From(r.Portfolio, r.CustomerName))
            .ToList();
    }
}
