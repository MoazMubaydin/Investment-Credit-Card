using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Enums;

namespace InvestmentCreditCard.Application.Liens.DTOs;

public sealed record LienDto(Guid Id, Guid CreditCardId, decimal Amount, LienStatus Status, DateTime CreatedAt)
{
    public static LienDto From(Lien lien)
    {
        return new(lien.Id, lien.CreditCardId, lien.Amount, lien.Status, lien.CreatedAt);
    }
}
