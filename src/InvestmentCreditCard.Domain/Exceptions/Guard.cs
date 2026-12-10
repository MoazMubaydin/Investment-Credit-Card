namespace InvestmentCreditCard.Domain.Exceptions;

internal static class Guard
{
    public static void Positive(decimal amount, string what)
    {
        if (amount <= 0m)
        {
            throw new DomainException(DomainErrors.AmountMustBePositive, $"{what} must be greater than zero.");
        }
    }
}
