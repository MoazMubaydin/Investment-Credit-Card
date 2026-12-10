using InvestmentCreditCard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentCreditCard.Infrastructure.Persistence.Configurations;

internal sealed class LienConfiguration : IEntityTypeConfiguration<Lien>
{
    public void Configure(EntityTypeBuilder<Lien> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Amount).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);
        builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(ModelConstants.EnumMaxLength);
        builder.Ignore(l => l.IsActive);

        builder.HasIndex(l => l.CreditCardId).IsUnique();
    }
}
