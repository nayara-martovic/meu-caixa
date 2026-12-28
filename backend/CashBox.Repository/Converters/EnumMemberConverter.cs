using System.Reflection;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CashBox.Repository.Converters
{
    /// <summary>Salva o enum com o texto do atributo EnumMember de cada opção.</summary>
    public class EnumMemberConverter<TEnum>() : ValueConverter<TEnum, string>(
        value => ToText[value],
        text => FromText[text])
        where TEnum : struct, Enum
    {
        private static readonly Dictionary<TEnum, string> ToText =
            Enum.GetValues<TEnum>().ToDictionary(value => value, GetText);

        private static readonly Dictionary<string, TEnum> FromText =
            ToText.ToDictionary(pair => pair.Value, pair => pair.Key);

        private static string GetText(TEnum value)
        {
            var name = value.ToString();
            var attribute = typeof(TEnum).GetField(name)!.GetCustomAttribute<EnumMemberAttribute>();

            return attribute?.Value
                ?? throw new InvalidOperationException($"{typeof(TEnum).Name}.{name} não tem EnumMember com Value.");
        }
    }
}
