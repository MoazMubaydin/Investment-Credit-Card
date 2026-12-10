using InvestmentCreditCard.Application.Common.Interfaces;

namespace InvestmentCreditCard.Infrastructure.Services;

internal sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow
    {
        get
        {
            return DateTime.UtcNow;
        }
    }
}
