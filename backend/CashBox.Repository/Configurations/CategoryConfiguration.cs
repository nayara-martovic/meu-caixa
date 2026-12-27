using CashBox.Commons.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("category");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasMaxLength(15)
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasMaxLength(15);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasIndex(x => x.Name)
                .IsUnique();

            // Categoria fixa, usada no pagamento da fatura do cartão.
            builder.HasData(new Category { Id = "cartao-fatura", Name = "Cartão Fatura" });
        }
    }
}
