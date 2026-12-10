using InvestmentCreditCard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvestmentCreditCard.Infrastructure.Persistence.Configurations;

internal sealed class CardTransactionConfiguration : IEntityTypeConfiguration<CardTransaction>
{
    public void Configure(EntityTypeBuilder<CardTransaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Amount).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);
        builder.Property(t => t.UtilizedAmountAfter).HasPrecision(ModelConstants.MoneyPrecision, ModelConstants.MoneyScale);
    }
}
