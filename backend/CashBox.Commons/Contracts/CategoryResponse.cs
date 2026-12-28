using CashBox.Commons.Domains;

namespace CashBox.Commons.Contracts
{
    public record CategoryResponse(string Id, string Name, string? Notes)
    {
        public static CategoryResponse FromEntity(Category entity) => new(entity.Id, entity.Name, entity.Notes);
    }
}
