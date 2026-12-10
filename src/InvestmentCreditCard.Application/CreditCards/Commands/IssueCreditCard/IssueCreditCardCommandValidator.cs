using FluentValidation;

namespace InvestmentCreditCard.Application.CreditCards.Commands.IssueCreditCard;

public sealed class IssueCreditCardCommandValidator : AbstractValidator<IssueCreditCardCommand>
{
    public IssueCreditCardCommandValidator()
    {
        RuleFor(x => x.PortfolioId).NotEmpty();
        RuleFor(x => x.LienAmount).GreaterThan(0m);
    }
}
