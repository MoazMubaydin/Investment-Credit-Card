using InvestmentCreditCard.Application.Common.Interfaces;
using InvestmentCreditCard.Application.Customers.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InvestmentCreditCard.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>;

public sealed class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly IReadDbContext _db;

    public GetCustomersQueryHandler(IReadDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        return await _db.Customers
                .OrderBy(c => c.Name)
                .Select(c => new CustomerDto(c.Id, c.Name, _db.Portfolios.Count(p => p.CustomerId == c.Id)))
                .ToListAsync(cancellationToken);
    }
}
