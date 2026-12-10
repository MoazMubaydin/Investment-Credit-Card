using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.ValueObjects;

namespace InvestmentCreditCard.Domain.Services;

public sealed record IssuedCreditCard(CreditCard Card, Lien Lien);

public static class CreditCardIssuer
{
    public static IssuedCreditCard Issue(Portfolio portfolio, decimal lienAmount, CardNumber cardNumber, DateTime utcNow)
    {
        var cardId = Guid.NewGuid();
        var lien = portfolio.PlaceLien(cardId, lienAmount, utcNow);
        var card = CreditCard.Issue(cardId, lien, cardNumber, creditLimit: lienAmount, utcNow);
        return new IssuedCreditCard(card, lien);
    }
}
