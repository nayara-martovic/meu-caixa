using System.Runtime.Serialization;

namespace CashBox.Commons.Enums
{
    /// <summary>O valor em EnumMember é o texto salvo no banco.</summary>
    public enum InvestmentTransactionType
    {
        [EnumMember(Value = "Aporte")]
        Deposit,

        [EnumMember(Value = "Resgate")]
        Withdrawal
    }
}
