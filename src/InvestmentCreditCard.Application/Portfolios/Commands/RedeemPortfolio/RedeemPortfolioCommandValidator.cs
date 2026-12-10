using FluentValidation;

namespace InvestmentCreditCard.Application.Portfolios.Commands.RedeemPortfolio;

public sealed class RedeemPortfolioCommandValidator : AbstractValidator<RedeemPortfolioCommand>
{
    public RedeemPortfolioCommandValidator()
    {
        RuleFor(x => x.PortfolioId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}
