using System.Runtime.Serialization;

namespace CashBox.Commons.Enums
{
    /// <summary>O valor em EnumMember é o texto salvo no banco.</summary>
    public enum RecurringExpenseType
    {
        [EnumMember(Value = "Mensal")]
        Monthly,

        [EnumMember(Value = "Anual")]
        Yearly,

        [EnumMember(Value = "Parcelada")]
        Installment
    }
}
