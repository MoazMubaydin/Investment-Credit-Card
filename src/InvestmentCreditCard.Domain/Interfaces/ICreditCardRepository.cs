using InvestmentCreditCard.Domain.Entities;

namespace InvestmentCreditCard.Domain.Interfaces;

public interface ICreditCardRepository
{
    Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> GetDelinquencyCandidateIdsAsync(DateTime fullyUtilizedAtOrBefore, CancellationToken cancellationToken);

    void Add(CreditCard card);
}
