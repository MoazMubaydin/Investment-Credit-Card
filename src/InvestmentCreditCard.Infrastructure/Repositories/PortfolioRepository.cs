using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using InvestmentCreditCard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Infrastructure.Repositories;

internal sealed class PortfolioRepository : IPortfolioRepository
{
    private readonly ApplicationDbContext _db;

    public PortfolioRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Portfolios.Include(p => p.Liens).SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
