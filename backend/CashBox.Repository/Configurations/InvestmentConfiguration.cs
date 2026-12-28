using CashBox.Commons.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashBox.Repository.Configurations
{
    public class InvestmentConfiguration : IEntityTypeConfiguration<Investment>
    {
        public void Configure(EntityTypeBuilder<Investment> builder)
        {
            builder.ToTable("investment");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(80);

            builder.Property(x => x.Type)
                .HasConversion<string>();

            builder.Property(x => x.Institution)
                .HasMaxLength(80);

            // O SQLite não guarda o fuso: grava em UTC e marca como UTC ao ler.
            builder.Property(x => x.UpdatedAt)
                .HasConversion(
                    value => value.ToUniversalTime(),
                    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        }
    }
}
