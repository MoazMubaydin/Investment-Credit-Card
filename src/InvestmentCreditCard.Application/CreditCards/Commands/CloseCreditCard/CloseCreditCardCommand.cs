using InvestmentCreditCard.Application.CreditCards.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.CloseCreditCard;

public sealed record CloseCreditCardCommand(Guid CreditCardId) : IRequest<CloseCreditCardResult>;
