using CashBox.Commons.Domains;
using CashBox.Commons.Enums;
using CashBox.Repository.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class InvestmentTransactionConfiguration : IEntityTypeConfiguration<InvestmentTransaction>
    {
        public void Configure(EntityTypeBuilder<InvestmentTransaction> builder)
        {
            builder.ToTable("investment_transaction");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .HasConversion(new EnumMemberConverter<InvestmentTransactionType>());

            // Ao excluir o investimento, os movimentos são excluídos junto.
            builder.HasOne(x => x.Investment)
                .WithMany()
                .HasForeignKey(x => x.InvestmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
