using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.CloseCreditCard;

public sealed class CloseCreditCardCommandHandler : IRequestHandler<CloseCreditCardCommand, CloseCreditCardResult>
{
    private readonly ICreditCardRepository _creditCards;
    private readonly IPortfolioRepository _portfolios;
    private readonly IUnitOfWork _unitOfWork;

    public CloseCreditCardCommandHandler(ICreditCardRepository creditCards, IPortfolioRepository portfolios, IUnitOfWork unitOfWork)
    {
        _creditCards = creditCards;
        _portfolios = portfolios;
        _unitOfWork = unitOfWork;
    }

    public async Task<CloseCreditCardResult> Handle(CloseCreditCardCommand request, CancellationToken cancellationToken)
    {
        var card = await _creditCards.GetByIdAsync(request.CreditCardId, cancellationToken)
            ?? throw new NotFoundException(nameof(CreditCard), request.CreditCardId);
        var portfolio = await _portfolios.GetByIdAsync(card.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), card.PortfolioId);

        var releasedLien = card.Close(portfolio);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CloseCreditCardResult(card.Id, card.Status, releasedLien.Id, portfolio.AvailableValue);
    }
}
