using MediatR;

namespace InvestmentCreditCard.Application.BackgroundJobs;

public sealed record MarkCardDelinquentCommand(Guid CreditCardId) : IRequest<bool>;
