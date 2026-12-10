using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.CreditCards.Queries.GetCreditCardById;

public sealed record GetCreditCardByIdQuery(Guid CreditCardId) : IRequest<CreditCardDetailsDto>;

public sealed class GetCreditCardByIdQueryHandler : IRequestHandler<GetCreditCardByIdQuery, CreditCardDetailsDto>
{
    private readonly IReadDbContext _db;

    public GetCreditCardByIdQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<CreditCardDetailsDto> Handle(GetCreditCardByIdQuery request, CancellationToken cancellationToken)
    {
        var card = await _db.CreditCards.SingleOrDefaultAsync(c => c.Id == request.CreditCardId, cancellationToken)
            ?? throw new NotFoundException(nameof(CreditCard), request.CreditCardId);

        var portfolio = await _db.Portfolios.Include(p => p.Liens)
            .SingleOrDefaultAsync(p => p.Id == card.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), card.PortfolioId);

        var customerName = await _db.Customers
            .Where(c => c.Id == portfolio.CustomerId)
            .Select(c => c.Name)
            .SingleOrDefaultAsync(cancellationToken) ?? string.Empty;

        return CreditCardDetailsDto.From(card, portfolio, customerName);
    }
}
