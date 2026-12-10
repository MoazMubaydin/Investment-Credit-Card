using InvestmentCreditCard.Domain.Entities;

namespace InvestmentCreditCard.Application.CreditCards.DTOs;

public sealed record CardTransactionDto(Guid Id, decimal Amount, decimal UtilizedAmountAfter, DateTime CreatedAt)
{
    public static CardTransactionDto From(CardTransaction t)
    {
        return new(t.Id, t.Amount, t.UtilizedAmountAfter, t.CreatedAt);
    }
}
