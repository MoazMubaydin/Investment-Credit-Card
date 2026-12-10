using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.UseCreditCard;

public sealed class UseCreditCardCommandHandler : IRequestHandler<UseCreditCardCommand, UseCreditCardResult>
{
    private readonly ICreditCardRepository _creditCards;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public UseCreditCardCommandHandler(ICreditCardRepository creditCards, IUnitOfWork unitOfWork, IDateTimeProvider clock)
    {
        _creditCards = creditCards;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<UseCreditCardResult> Handle(UseCreditCardCommand request, CancellationToken cancellationToken)
    {
        var card = await _creditCards.GetByIdAsync(request.CreditCardId, cancellationToken)
            ?? throw new NotFoundException(nameof(CreditCard), request.CreditCardId);

        card.UseCredit(request.Amount, _clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UseCreditCardResult(card.Id, request.Amount, card.UtilizedAmount, card.RemainingCredit, card.IsAtRisk);
    }
}
