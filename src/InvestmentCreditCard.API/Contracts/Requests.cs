namespace InvestmentCreditCard.API.Contracts;

public sealed record RedeemPortfolioRequest(decimal Amount);

public sealed record IssueCreditCardRequest(Guid PortfolioId, decimal LienAmount);

public sealed record UseCreditCardRequest(decimal Amount);
