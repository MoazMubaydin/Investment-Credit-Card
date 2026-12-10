using InvestmentCreditCard.Application.CreditCards.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Commands.IssueCreditCard;

public sealed record IssueCreditCardCommand(Guid PortfolioId, decimal LienAmount) : IRequest<IssueCreditCardResult>;
