using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.CreditCards.Queries.GetCardUsageHistory;

public sealed record GetCardUsageHistoryQuery(Guid CreditCardId) : IRequest<IReadOnlyList<CardTransactionDto>>;

public sealed class GetCardUsageHistoryQueryHandler : IRequestHandler<GetCardUsageHistoryQuery, IReadOnlyList<CardTransactionDto>>
{
    private readonly IReadDbContext _db;

    public GetCardUsageHistoryQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CardTransactionDto>> Handle(GetCardUsageHistoryQuery request, CancellationToken cancellationToken)
    {
        if (!await _db.CreditCards.AnyAsync(c => c.Id == request.CreditCardId, cancellationToken))
        {
            throw new NotFoundException(nameof(CreditCard), request.CreditCardId);
        }

        var transactions = await _db.CardTransactions
            .Where(t => t.CreditCardId == request.CreditCardId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return transactions.Select(CardTransactionDto.From).ToList();
    }
}
