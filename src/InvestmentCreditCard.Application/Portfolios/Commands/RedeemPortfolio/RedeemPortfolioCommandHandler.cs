using InvestmentCreditCard.Application.Common.Exceptions;
using InvestmentCreditCard.Application.Portfolios.DTOs;
using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.Interfaces;
using MediatR;

namespace InvestmentCreditCard.Application.Portfolios.Commands.RedeemPortfolio;

public sealed class RedeemPortfolioCommandHandler : IRequestHandler<RedeemPortfolioCommand, RedeemPortfolioResult>
{
    private readonly IPortfolioRepository _portfolios;
    private readonly IUnitOfWork _unitOfWork;

    public RedeemPortfolioCommandHandler(
        IPortfolioRepository portfolios, IUnitOfWork unitOfWork)
    {
        _portfolios = portfolios;
        _unitOfWork = unitOfWork;
    }

    public async Task<RedeemPortfolioResult> Handle(RedeemPortfolioCommand request, CancellationToken cancellationToken)
    {
        var portfolio = await _portfolios.GetByIdAsync(request.PortfolioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Portfolio), request.PortfolioId);

        portfolio.Redeem(request.Amount);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RedeemPortfolioResult(
            portfolio.Id, request.Amount, portfolio.TotalValue, portfolio.LienAmount, portfolio.AvailableValue);
    }
}
