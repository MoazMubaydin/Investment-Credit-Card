namespace InvestmentCreditCard.Domain.Entities;

public sealed class Customer
{
    private Customer()
    {
        Name = string.Empty;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }

    public static Customer Create(Guid id, string name)
    {
        return new() { Id = id, Name = name };
    }
}
