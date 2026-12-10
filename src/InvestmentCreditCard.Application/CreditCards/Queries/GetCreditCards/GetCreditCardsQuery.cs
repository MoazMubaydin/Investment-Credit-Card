using InvestmentCreditCard.Application.CreditCards.DTOs;
using MediatR;

namespace InvestmentCreditCard.Application.CreditCards.Queries.GetCreditCards;

public sealed record GetCreditCardsQuery(Guid? CustomerId) : IRequest<IReadOnlyList<CreditCardSummaryDto>>;
