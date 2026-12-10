namespace InvestmentCreditCard.Infrastructure.Persistence;

public static class SeedData
{
    public static class Customers
    {
        public static readonly Guid AliceMorgan = Guid.Parse("c1000000-0000-0000-0000-000000000001");
        public static readonly Guid BrunoOkafor = Guid.Parse("c1000000-0000-0000-0000-000000000002");
        public static readonly Guid ChenWei = Guid.Parse("c1000000-0000-0000-0000-000000000003");
    }

    public static class Portfolios
    {
        public static readonly Guid AliceBasic = Guid.Parse("a1000000-0000-0000-0000-000000000001");
        public static readonly Guid AlicePremium = Guid.Parse("a1000000-0000-0000-0000-000000000002");
        public static readonly Guid BrunoPlus = Guid.Parse("a1000000-0000-0000-0000-000000000003");
        public static readonly Guid BrunoBasic = Guid.Parse("a1000000-0000-0000-0000-000000000004");
        public static readonly Guid ChenPremium = Guid.Parse("a1000000-0000-0000-0000-000000000005");
        public static readonly Guid ChenPlus = Guid.Parse("a1000000-0000-0000-0000-000000000006");
    }
}
