using System.Text;
using CashBox.Api.Helpers;
using CashBox.Commons.Contracts;
using CashBox.Commons.Domains;
using CashBox.Commons.Exceptions;
using CashBox.Commons.Interfaces.Repositories;
using CashBox.Commons.Interfaces.Services;

namespace CashBox.Api.Services
{
    public class CategoryService(ICategoryRepository repository) : ICategoryService
    {
        private const string CardStatementId = "cartao-fatura";

        public Task<List<Category>> ListAsync(CancellationToken cancellationToken) =>
            repository.ListAsync(cancellationToken);

        public async Task<Category> GetAsync(string id, CancellationToken cancellationToken) =>
            await repository.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Categoria não encontrada.");

        public async Task<Category> CreateAsync(CategoryRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            await ValidateNameAsync(request.Name!, null, cancellationToken);

            var entity = new Category { Id = GenerateId(request.Name!) };
            Apply(request, entity);

            await repository.AddAsync(entity, cancellationToken);

            return entity;
        }

        public async Task<Category> UpdateAsync(
            string id, CategoryRequest request, CancellationToken cancellationToken)
        {
            RequestValidator.Validate(request);

            var entity = await GetAsync(id, cancellationToken);

            await ValidateNameAsync(request.Name!, id, cancellationToken);

            Apply(request, entity);
            await repository.UpdateAsync(entity, cancellationToken);

            return entity;
        }

        public async Task DeleteAsync(string id, CancellationToken cancellationToken)
        {
            var entity = await GetAsync(id, cancellationToken);

            if (entity.Id == CardStatementId)
            {
                throw new CannotBeDeletedException(
                    "Esta categoria é usada no pagamento da fatura e não pode ser excluída.");
            }

            if (await repository.IsInUseAsync(entity.Id, cancellationToken))
            {
                throw new InUseException("A categoria está em uso e não pode ser excluída.");
            }

            await repository.DeleteAsync(entity, cancellationToken);
        }

        /// <summary>Lança uma exceção se o nome não puder ser usado. Sem currentId, é uma categoria nova.</summary>
        private async Task ValidateNameAsync(string name, string? currentId, CancellationToken cancellationToken)
        {
            var generatedId = GenerateId(name);

            if (generatedId.Length == 0)
            {
                throw new InvalidValueException(
                    "O nome precisa ter pelo menos uma letra ou número.", nameof(CategoryRequest.Name));
            }

            var sameName = await repository.FindByNameAsync(name.Trim(), cancellationToken);

            if (sameName is not null && sameName.Id != currentId)
            {
                throw new AlreadyExistsException(
                    $"Já existe uma categoria com o nome \"{sameName.Name}\".");
            }

            // Os nomes podem ser diferentes e gerar o mesmo Id, como "Saúde" e "saude".
            var otherCategory = await repository.FindAsync(generatedId, cancellationToken);

            if (otherCategory is not null && otherCategory.Id != currentId)
            {
                throw new AlreadyExistsException(
                    $"O identificador \"{generatedId}\" já é usado pela categoria \"{otherCategory.Name}\".");
            }
        }

        /// <summary>Sem acentos, em minúsculas, com traço no lugar dos espaços e sem outros símbolos.</summary>
        private static string GenerateId(string name)
        {
            var letters = name
                .Normalize(NormalizationForm.FormD)
                .ToLowerInvariant()
                .Where(x => char.IsAsciiLetterOrDigit(x) || x == '-' || char.IsWhiteSpace(x))
                .Select(x => char.IsWhiteSpace(x) ? '-' : x)
                .ToArray();

            // Junta traços seguidos e tira os das pontas: "Casa & Lazer" vira "casa-lazer".
            return string.Join('-', new string(letters).Split('-', StringSplitOptions.RemoveEmptyEntries));
        }

        private static void Apply(CategoryRequest request, Category entity)
        {
            entity.Name = request.Name!.Trim();
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        }
    }
}
