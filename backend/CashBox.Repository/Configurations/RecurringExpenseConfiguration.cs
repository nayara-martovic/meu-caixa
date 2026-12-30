using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Repository.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class RecurringExpenseConfiguration : IEntityTypeConfiguration<RecurringExpense>
    {
        public void Configure(EntityTypeBuilder<RecurringExpense> builder)
        {
            builder.ToTable("recurring_expense");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description)
                .HasMaxLength(120);

            builder.Property(x => x.NormalizedDescription)
                .HasMaxLength(120);

            builder.Property(x => x.Type)
                .HasConversion(new EnumMemberConverter<RecurringExpenseType>());

            builder.Property(x => x.IsVariableAmount)
                .HasDefaultValue(false);

            builder.Property(x => x.PaymentMethod)
                .HasConversion(new EnumMemberConverter<PaymentMethod>());

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(x => x.Description)
                .IsUnique();

            // Só para a busca ser rápida. A chave única é a Description.
            builder.HasIndex(x => x.NormalizedDescription);

            builder.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CreditCard)
                .WithMany()
                .HasForeignKey(x => x.CreditCardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Bank)
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
