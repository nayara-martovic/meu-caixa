using CashBox.Commons.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class IncomeConfiguration : IEntityTypeConfiguration<Income>
    {
        public void Configure(EntityTypeBuilder<Income> builder)
        {
            builder.ToTable("income");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description)
                .HasMaxLength(120);

            builder.Property(x => x.DiscountCents)
                .HasDefaultValue(0L);

            builder.Property(x => x.FinalAmountCents)
                .HasComputedColumnSql("\"original_amount_cents\" - \"discount_cents\"");

            builder.Property(x => x.IsReceived)
                .HasDefaultValue(false);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasOne(x => x.Bank)
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
