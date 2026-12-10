namespace InvestmentCreditCard.Application.BackgroundJobs;

public interface ICardDelinquencyService
{
    Task<DelinquencyRunResult> RunAsync(CancellationToken cancellationToken);
}
