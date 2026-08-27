using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Teknoroma.DataAccess.Configurations
{
    public class SaleConfiguration : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.Property(x => x.SaleNumber).IsRequired().HasMaxLength(50);
            builder.Property(x => x.ExchangeRateUSD).HasColumnType("decimal(18,4)"); // Kurlar genelde 4 haneli tutulur
            builder.Property(x => x.ExchangeRateEUR).HasColumnType("decimal(18,4)");
        }
    }

    public class SaleDetailConfiguration : IEntityTypeConfiguration<SaleDetail>
    {
        public void Configure(EntityTypeBuilder<SaleDetail> builder)
        {
            builder.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        }
    }

    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ExchangeRateUSD).HasColumnType("decimal(18,4)");
            builder.Property(x => x.ExchangeRateEUR).HasColumnType("decimal(18,4)");
        }
    }
}