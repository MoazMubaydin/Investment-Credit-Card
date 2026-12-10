using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext, IUnitOfWork, IReadDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers
    {
        get
        {
            return Set<Customer>();
        }
    }

    public DbSet<Portfolio> Portfolios
    {
        get
        {
            return Set<Portfolio>();
        }
    }

    public DbSet<Lien> Liens
    {
        get
        {
            return Set<Lien>();
        }
    }

    public DbSet<CreditCard> CreditCards
    {
        get
        {
            return Set<CreditCard>();
        }
    }

    public DbSet<CardTransaction> CardTransactions
    {
        get
        {
            return Set<CardTransaction>();
        }
    }

    IQueryable<Customer> IReadDbContext.Customers
    {
        get
        {
            return Customers.AsNoTracking();
        }
    }

    IQueryable<Portfolio> IReadDbContext.Portfolios
    {
        get
        {
            return Portfolios.AsNoTracking();
        }
    }

    IQueryable<Lien> IReadDbContext.Liens
    {
        get
        {
            return Liens.AsNoTracking();
        }
    }

    IQueryable<CreditCard> IReadDbContext.CreditCards
    {
        get
        {
            return CreditCards.AsNoTracking();
        }
    }

    IQueryable<CardTransaction> IReadDbContext.CardTransactions
    {
        get
        {
            return CardTransactions.AsNoTracking();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
