using InvestmentCreditCard.Domain.Entities;
using InvestmentCreditCard.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentCreditCard.Infrastructure.Persistence.Configurations;

internal sealed class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
{
    public void Configure(EntityTypeBuilder<CreditCard> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.CardNumber)
            .HasConversion(number => number.Value, value => CardNumber.Create(value))
            .HasMaxLength(CardNumber.Length)
            .IsRequired();
        builder.HasIndex(c => c.CardNumber).IsUnique();

        builder.Property(c => c.CreditLimit).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);
        builder.Property(c => c.UtilizedAmount).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(ModelConstants.EnumMaxLength);

        builder.Ignore(c => c.RemainingCredit);
        builder.Ignore(c => c.IsAtRisk);

        builder.HasOne<Portfolio>().WithMany().HasForeignKey(c => c.PortfolioId).IsRequired();
        builder.HasOne<Lien>().WithOne().HasForeignKey<CreditCard>(c => c.LienId).IsRequired();

        builder.HasMany(c => c.Transactions).WithOne().HasForeignKey(t => t.CreditCardId).IsRequired();
        builder.Navigation(c => c.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
