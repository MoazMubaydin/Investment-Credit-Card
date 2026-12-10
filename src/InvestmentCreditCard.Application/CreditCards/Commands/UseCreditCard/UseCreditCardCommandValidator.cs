using FluentValidation;

namespace InvestmentCreditCard.Application.CreditCards.Commands.UseCreditCard;

public sealed class UseCreditCardCommandValidator : AbstractValidator<UseCreditCardCommand>
{
    public UseCreditCardCommandValidator()
    {
        RuleFor(x => x.CreditCardId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}
