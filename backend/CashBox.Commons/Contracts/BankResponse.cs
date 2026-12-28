using CashBox.Commons.Domains;

namespace CashBox.Commons.Contracts
{
    public record BankResponse(int Id, string Name, bool IsActive)
    {
        public static BankResponse FromEntity(Bank entity) => new(entity.Id, entity.Name, entity.IsActive);
    }
}
