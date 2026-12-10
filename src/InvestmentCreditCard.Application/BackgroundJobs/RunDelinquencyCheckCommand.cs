using MediatR;

namespace InvestmentCreditCard.Application.BackgroundJobs;

public sealed record RunDelinquencyCheckCommand : IRequest<DelinquencyRunResult>;

public sealed class RunDelinquencyCheckCommandHandler : IRequestHandler<RunDelinquencyCheckCommand, DelinquencyRunResult>
{
    private readonly ICardDelinquencyService _delinquencyService;

    public RunDelinquencyCheckCommandHandler(ICardDelinquencyService delinquencyService)
    {
        _delinquencyService = delinquencyService;
    }

    public Task<DelinquencyRunResult> Handle(RunDelinquencyCheckCommand request, CancellationToken cancellationToken)
    {
        return _delinquencyService.RunAsync(cancellationToken);
    }
}
