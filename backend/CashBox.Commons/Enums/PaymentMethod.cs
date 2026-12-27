using System.Runtime.Serialization;

namespace CashBox.Commons.Enums
{
    /// <summary>O valor em EnumMember é o texto salvo no banco.</summary>
    public enum PaymentMethod
    {
        [EnumMember(Value = "Credito")]
        Credit,

        [EnumMember(Value = "Debito")]
        Debit,

        [EnumMember(Value = "ContaPix")]
        BankTransfer,

        [EnumMember(Value = "DebitoAutomatico")]
        AutoDebit,

        [EnumMember(Value = "Dinheiro")]
        Cash
    }
}
