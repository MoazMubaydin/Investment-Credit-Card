using InvestmentCreditCard.Application.BackgroundJobs;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InvestmentCreditCard.Infrastructure.BackgroundJobs;

public sealed class CardDelinquencyService : ICardDelinquencyService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDateTimeProvider _clock;
    private readonly DelinquencyOptions _options;
    private readonly ILogger<CardDelinquencyService> _logger;

    public CardDelinquencyService(
        IServiceScopeFactory scopeFactory,
        IDateTimeProvider clock,
        IOptions<DelinquencyOptions> options,
        ILogger<CardDelinquencyService> logger)
    {
        _scopeFactory = scopeFactory;
        _clock = clock;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<DelinquencyRunResult> RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Guid> candidates;
        await using (var scope = _scopeFactory.CreateAsyncScope())
        {
            candidates = await scope.ServiceProvider.GetRequiredService<ICreditCardRepository>()
                .GetDelinquencyCandidateIdsAsync(_clock.UtcNow - _options.Threshold, cancellationToken);
        }

        var marked = 0;
        var failed = 0;
        foreach (var cardId in candidates)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                if (await scope.ServiceProvider.GetRequiredService<ISender>().Send(new MarkCardDelinquentCommand(cardId), cancellationToken))
                {
                    marked++;
                    _logger.LogInformation("Card {CreditCardId} marked delinquent and its portfolio frozen", cardId);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failed++;
                _logger.LogError(ex, "Delinquency processing failed for card {CreditCardId}", cardId);
            }
        }

        _logger.LogInformation(
            "Delinquency scan finished: {CandidateCount} candidate(s), {MarkedCount} marked delinquent, {FailedCount} failed",
            candidates.Count, marked, failed);

        return new DelinquencyRunResult(candidates.Count, marked, failed);
    }
}
