namespace InvestmentCreditCard.Domain.Exceptions;

public static class DomainErrors
{
    public const string AmountMustBePositive = "amount_must_be_positive";
    public const string PortfolioFrozen = "portfolio_frozen";
    public const string InsufficientAvailableValue = "insufficient_available_value";
    public const string LiensExceedPortfolioValue = "liens_exceed_portfolio_value";
    public const string LienReleaseRequiresClosedCard = "lien_release_requires_closed_card";
    public const string CardNotActive = "card_not_active";
    public const string CardAlreadyClosed = "card_already_closed";
    public const string CreditLimitExceeded = "credit_limit_exceeded";
    public const string InvalidCardNumber = "invalid_card_number";
    public const string InvalidArgument = "invalid_argument";
}
