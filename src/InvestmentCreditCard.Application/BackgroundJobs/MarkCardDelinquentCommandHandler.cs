using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace InvestmentCreditCard.Application.BackgroundJobs;

public sealed class MarkCardDelinquentCommandHandler : IRequestHandler<MarkCardDelinquentCommand, bool>
{
    private readonly ICreditCardRepository _creditCards;
    private readonly IPortfolioRepository _portfolios;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;
    private readonly DelinquencyOptions _options;

    public MarkCardDelinquentCommandHandler(
        ICreditCardRepository creditCards,
        IPortfolioRepository portfolios,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock,
        IOptions<DelinquencyOptions> options)
    {
        _creditCards = creditCards;
        _portfolios = portfolios;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _options = options.Value;
    }

    public async Task<bool> Handle(MarkCardDelinquentCommand request, CancellationToken cancellationToken)
    {
        var card = await _creditCards.GetByIdAsync(request.CreditCardId, cancellationToken)
            ?? throw new NotFoundException(nameof(CreditCard), request.CreditCardId);

        if (!card.IsEligibleForDelinquency(_options.Threshold, _clock.UtcNow))
        {
            return false;
        }

        var portfolio = await _portfolios.GetByIdAsync(card.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), card.PortfolioId);

        card.MarkDelinquent(portfolio);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
