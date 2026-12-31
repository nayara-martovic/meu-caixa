namespace CashBox.Commons.Helpers
{
    /// <summary>Converte os valores entre a API, em reais com casas decimais, e o banco, em centavos.</summary>
    public static class MoneyHelper
    {
        /// <summary>Menor valor acima de zero que não vira zero ao ser salvo.</summary>
        public const string MinValue = "0.01";

        /// <summary>Limite para o valor em centavos sempre caber em um long.</summary>
        public const string MaxValue = "999999999999.99";

        /// <summary>O mesmo que MaxValue, para usar em contas. Atributos só aceitam o texto.</summary>
        public const decimal MaxAmount = 999_999_999_999.99m;

        /// <summary>Trunca na segunda casa decimal, sem arredondar: 10.999 vira 1099.</summary>
        public static long ToCents(decimal value) => (long)decimal.Truncate(value * 100);

        /// <inheritdoc cref="ToCents(decimal)"/>
        public static long? ToCents(decimal? value) => value is null ? null : ToCents(value.Value);

        public static decimal FromCents(long cents) => cents / 100m;

        public static decimal? FromCents(long? cents) => cents is null ? null : cents / 100m;
    }
}