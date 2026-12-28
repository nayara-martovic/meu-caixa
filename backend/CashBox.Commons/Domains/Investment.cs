using CashBox.Commons.Enums;

namespace CashBox.Commons.Domains
{
    public class Investment
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public InvestmentType Type { get; set; }

        public string Institution { get; set; } = string.Empty;

        public long CurrentValueCents { get; set; }

        /// <summary>Última atualização do valor atual, em UTC.</summary>
        public DateTime UpdatedAt { get; set; }
    }
}
