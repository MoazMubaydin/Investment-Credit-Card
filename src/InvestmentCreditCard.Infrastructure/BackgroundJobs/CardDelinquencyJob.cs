using Hangfire;
using InvestmentCreditCard.Application.BackgroundJobs;

namespace InvestmentCreditCard.Infrastructure.BackgroundJobs;

public sealed class CardDelinquencyJob
{
    public const string RecurringJobId = "card-delinquency-scan";

    private readonly ICardDelinquencyService _delinquencyService;

    public CardDelinquencyJob(ICardDelinquencyService delinquencyService)
    {
        _delinquencyService = delinquencyService;
    }

    [AutomaticRetry(Attempts = 0)]
    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        return _delinquencyService.RunAsync(cancellationToken);
    }
}
