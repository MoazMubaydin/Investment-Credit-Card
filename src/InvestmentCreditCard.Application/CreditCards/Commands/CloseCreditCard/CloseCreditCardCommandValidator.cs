using FluentValidation;

namespace InvestmentCreditCard.Application.CreditCards.Commands.CloseCreditCard;

public sealed class CloseCreditCardCommandValidator : AbstractValidator<CloseCreditCardCommand>
{
    public CloseCreditCardCommandValidator()
    {
        RuleFor(x => x.CreditCardId).NotEmpty();
    }
}
