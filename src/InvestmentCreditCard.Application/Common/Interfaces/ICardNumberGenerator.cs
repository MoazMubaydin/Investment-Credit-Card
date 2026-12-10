using InvestmentCreditCard.Domain.ValueObjects;

namespace InvestmentCreditCard.Application.Common.Interfaces;

public interface ICardNumberGenerator
{
    CardNumber Generate();
}
