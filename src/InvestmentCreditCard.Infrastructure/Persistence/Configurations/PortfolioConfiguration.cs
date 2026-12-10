using InvestmentCreditCard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentCreditCard.Infrastructure.Persistence.Configurations;

internal sealed class PortfolioConfiguration : IEntityTypeConfiguration<Portfolio>
{
    public void Configure(EntityTypeBuilder<Portfolio> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.PortfolioType).HasConversion<string>().HasMaxLength(ModelConstants.EnumMaxLength);
        builder.Property(p => p.TotalValue).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);

        builder.Ignore(p => p.LienAmount);
        builder.Ignore(p => p.AvailableValue);

        builder.HasOne<Customer>().WithMany().HasForeignKey(p => p.CustomerId).IsRequired();

        builder.HasMany(p => p.Liens).WithOne().HasForeignKey(l => l.PortfolioId).IsRequired();
        builder.Navigation(p => p.Liens).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
