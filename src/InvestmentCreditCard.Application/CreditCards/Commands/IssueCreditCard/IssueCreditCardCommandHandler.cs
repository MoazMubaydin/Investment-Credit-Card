using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using InvestmentCreditCard.Domain.Services;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.IssueCreditCard;

public sealed class IssueCreditCardCommandHandler : IRequestHandler<IssueCreditCardCommand, IssueCreditCardResult>
{
    private readonly IPortfolioRepository _portfolios;
    private readonly ICreditCardRepository _creditCards;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICardNumberGenerator _cardNumberGenerator;
    private readonly IDateTimeProvider _clock;

    public IssueCreditCardCommandHandler(
        IPortfolioRepository portfolios,
        ICreditCardRepository creditCards,
        IUnitOfWork unitOfWork,
        ICardNumberGenerator cardNumberGenerator,
        IDateTimeProvider clock)
    {
        _portfolios = portfolios;
        _creditCards = creditCards;
        _unitOfWork = unitOfWork;
        _cardNumberGenerator = cardNumberGenerator;
        _clock = clock;
    }

    public async Task<IssueCreditCardResult> Handle(IssueCreditCardCommand request, CancellationToken cancellationToken)
    {
        var portfolio = await _portfolios.GetByIdAsync(request.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), request.PortfolioId);

        var (card, lien) = CreditCardIssuer.Issue(portfolio, request.LienAmount, _cardNumberGenerator.Generate(), _clock.UtcNow);

        _creditCards.Add(card);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new IssueCreditCardResult(card.Id, lien.Id, card.CardNumber.Masked, card.CreditLimit);
    }
}
