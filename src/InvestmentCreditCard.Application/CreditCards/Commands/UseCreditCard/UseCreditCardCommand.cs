using InvestmentCreditCard.Application.CreditCards.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.UseCreditCard;

public sealed record UseCreditCardCommand(Guid CreditCardId, decimal Amount) : IRequest<UseCreditCardResult>;
