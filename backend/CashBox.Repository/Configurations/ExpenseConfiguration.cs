using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Repository.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("expense");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description)
                .HasMaxLength(120);

            builder.Property(x => x.DiscountCents)
                .HasDefaultValue(0L);

            builder.Property(x => x.FinalAmountCents)
                .HasComputedColumnSql("\"original_amount_cents\" - \"discount_cents\"");

            builder.Property(x => x.IsPaid)
                .HasDefaultValue(false);

            builder.Property(x => x.PaymentMethod)
                .HasConversion(new EnumMemberConverter<PaymentMethod>());

            builder.Property(x => x.StatementMonth)
                .HasMaxLength(7);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasIndex(x => new { x.RecurringExpenseId, x.OccurrenceNumber })
                .IsUnique();

            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Bank)
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CreditCard)
                .WithMany()
                .HasForeignKey(x => x.CreditCardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.RecurringExpense)
                .WithMany()
                .HasForeignKey(x => x.RecurringExpenseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
