using InvestmentCreditCard.Domain.Entities;

namespace InvestmentCreditCard.Application.Common.Interfaces;

public interface IReadDbContext
{
    IQueryable<Customer> Customers { get; }
    IQueryable<Portfolio> Portfolios { get; }
    IQueryable<Lien> Liens { get; }
    IQueryable<CreditCard> CreditCards { get; }
    IQueryable<CardTransaction> CardTransactions { get; }
}
