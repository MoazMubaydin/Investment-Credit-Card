using InvestmentCreditCard.Domain.Entities;

namespace InvestmentCreditCard.Domain.Interfaces;

public interface IPortfolioRepository
{
    Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
