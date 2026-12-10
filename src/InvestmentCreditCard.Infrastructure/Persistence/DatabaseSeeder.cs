using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;
using InvestmentCreditCard.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Infrastructure.Persistence;

public sealed class DatabaseSeeder
{
    private const int DelinquencyDemoHoursAtFullLimit = 30;

    private readonly ApplicationDbContext _db;
    private readonly ICardNumberGenerator _cardNumbers;
    private readonly IDateTimeProvider _clock;

    public DatabaseSeeder(ApplicationDbContext db, ICardNumberGenerator cardNumbers, IDateTimeProvider clock)
    {
        _db = db;
        _cardNumbers = cardNumbers;
        _clock = clock;
    }

    public async Task SeedAsync()
    {
        if (await _db.Customers.AnyAsync())
        {
            return;
        }

        var now = _clock.UtcNow;
        var created = now.AddDays(-60);

        _db.Customers.AddRange(
            Customer.Create(SeedData.Customers.AliceMorgan, "Alice Morgan"),
            Customer.Create(SeedData.Customers.BrunoOkafor, "Bruno Okafor"),
            Customer.Create(SeedData.Customers.ChenWei, "Chen Wei"));

        var aliceBasic = Portfolio.Create(SeedData.Portfolios.AliceBasic, SeedData.Customers.AliceMorgan, PortfolioType.Basic, 25_000m, created);
        var alicePremium = Portfolio.Create(SeedData.Portfolios.AlicePremium, SeedData.Customers.AliceMorgan, PortfolioType.Premium, 250_000m, created);
        var brunoPlus = Portfolio.Create(SeedData.Portfolios.BrunoPlus, SeedData.Customers.BrunoOkafor, PortfolioType.Plus, 100_000m, created);
        var brunoBasic = Portfolio.Create(SeedData.Portfolios.BrunoBasic, SeedData.Customers.BrunoOkafor, PortfolioType.Basic, 15_000m, created);
        var chenPremium = Portfolio.Create(SeedData.Portfolios.ChenPremium, SeedData.Customers.ChenWei, PortfolioType.Premium, 500_000m, created);
        var chenPlus = Portfolio.Create(SeedData.Portfolios.ChenPlus, SeedData.Customers.ChenWei, PortfolioType.Plus, 75_000m, created);
        _db.Portfolios.AddRange(aliceBasic, alicePremium, brunoPlus, brunoBasic, chenPremium, chenPlus);

        Issue(alicePremium, 40_000m, created).UseCredit(12_500m, now.AddDays(-5));

        Issue(brunoPlus, 40_000m, created).UseCredit(40_000m, now.AddHours(-DelinquencyDemoHoursAtFullLimit));

        Issue(chenPremium, 50_000m, created).UseCredit(45_000m, now.AddDays(-3));
        Issue(chenPremium, 20_000m, created);

        await _db.SaveChangesAsync();
    }

    private CreditCard Issue(Portfolio portfolio, decimal lienAmount, DateTime issuedAt)
    {
        var (card, _) = CreditCardIssuer.Issue(portfolio, lienAmount, _cardNumbers.Generate(), issuedAt);
        _db.CreditCards.Add(card);
        return card;
    }
}
