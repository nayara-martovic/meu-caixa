using CashBox.Commons.Domains;
using Microsoft.EntityFrameworkCore;

namespace CashBox.Repository
{
    public class CashBoxDbContext(DbContextOptions<CashBoxDbContext> options) : DbContext(options)
    {
        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Bank> Banks => Set<Bank>();

        public DbSet<RecurringExpense> RecurringExpenses => Set<RecurringExpense>();

        public DbSet<Expense> Expenses => Set<Expense>();

        public DbSet<Income> Incomes => Set<Income>();

        public DbSet<CreditCard> CreditCards => Set<CreditCard>();

        public DbSet<CreditCardTransaction> CreditCardTransactions => Set<CreditCardTransaction>();

        public DbSet<Investment> Investments => Set<Investment>();

        public DbSet<InvestmentTransaction> InvestmentTransactions => Set<InvestmentTransaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Colunas, chaves e índices em snake_case no banco.
            optionsBuilder.UseSnakeCaseNamingConvention();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CashBoxDbContext).Assembly);
        }
    }
}
