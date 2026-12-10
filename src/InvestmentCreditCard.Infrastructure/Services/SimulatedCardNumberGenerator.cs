using System.Security.Cryptography;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.ValueObjects;

namespace InvestmentCreditCard.Infrastructure.Services;

internal sealed class SimulatedCardNumberGenerator : ICardNumberGenerator
{
    public CardNumber Generate()
    {
        return CardNumber.Create(string.Concat(Enumerable.Range(0, CardNumber.Length).Select(_ => RandomNumberGenerator.GetInt32(0, 10))));
    }
}
