using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;
using InvestmentCreditCard.Domain.Interfaces;
using InvestmentCreditCard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Infrastructure.Repositories;

internal sealed class CreditCardRepository : ICreditCardRepository
{
    private readonly ApplicationDbContext _db;

    public CreditCardRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.CreditCards.SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetDelinquencyCandidateIdsAsync(
        DateTime fullyUtilizedAtOrBefore, CancellationToken cancellationToken)
    {
        return await _db.CreditCards
                .AsNoTracking()
                .Where(c => c.Status == CreditCardStatus.Active
                            && c.UtilizedAmount == c.CreditLimit
                            && c.FullyUtilizedAt != null
                            && c.FullyUtilizedAt <= fullyUtilizedAtOrBefore)
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);
    }

    public void Add(CreditCard card)
    {
        _db.CreditCards.Add(card);
    }
}
