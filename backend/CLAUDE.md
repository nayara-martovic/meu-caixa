# Backend do MeuCaixa (CashBox)

## Nomenclatura do banco

O banco é SQLite, acessado com Entity Framework Core.

- Tabelas, colunas, chaves e índices usam `snake_case`, em inglês. Tabelas ficam no singular. Exemplo: `CreditCardTransaction.CategoryId` no código é `credit_card_transaction.category_id` no banco.
- No código C#, classes e propriedades continuam em `PascalCase`.
- O pacote `EFCore.NamingConventions`, ligado no `CashBoxDbContext`, converte colunas, chaves e índices. Não use `HasColumnName` só para isso.
- O nome da tabela é escrito na classe de configuração, já em `snake_case`: `builder.ToTable("credit_card_transaction")`.
- SQL escrito à mão, como em `HasComputedColumnSql`, usa os nomes do banco: `original_amount_cents`, não `OriginalAmountCents`.
- Todo enum salvo no banco é gravado como texto em português, sem acentos nem espaços. As opções ficam em inglês no código, e o texto salvo vai no `EnumMember` de cada uma: `HasConversion(new EnumMemberConverter<PaymentMethod>())`.
- `InvestmentType` já tem as opções em português no código, então usa só `HasConversion<string>()`.

## Classes de entidade (`CashBox.Commons/Domains`)

- As propriedades de vínculo, que apontam para outra entidade, ficam por último na classe, depois de todos os campos da tabela. Os Ids dos vínculos, como `CategoryId`, são campos e ficam junto com os outros.

Exemplo, em `CreditCardTransaction`:

```csharp
public int CreditCardId { get; set; }

public string CategoryId { get; set; } = string.Empty;

// ... outros campos ...

public int? RecurringExpenseId { get; set; }

public string? Notes { get; set; }

public CreditCard CreditCard { get; set; } = null!;

public Category Category { get; set; } = null!;

public RecurringExpense? RecurringExpense { get; set; }
```

## Contracts e Dtos

- `CashBox.Commons/Contracts`: o que a API recebe e devolve, com os sufixos `Request` e `Response`. Exemplos: `CategoryRequest` e `CategoryResponse`.
- `CashBox.Commons/Dtos`: o que é usado só internamente, entre services ou entre service e repository, com o sufixo `Dto`.
- As duas pastas ficam no Commons porque as interfaces usam essas classes, e o Commons não pode referenciar o Api.

### Valores em dinheiro

- Na API, os valores são recebidos e devolvidos em reais, com casas decimais (`decimal`), e sem sufixo no nome: `Amount`, `CreditLimit`.
- Nas entidades e no banco, continuam em centavos (`long`), com o sufixo `Cents`: `AmountCents`, `CreditLimitCents`.
- A conversão é feita só com o `MoneyHelper`, de `CashBox.Commons/Helpers`: `ToCents` na service, ao preencher a entidade, e `FromCents` no `Response`.
- `ToCents` trunca na segunda casa decimal, sem arredondar: `10.999` vira `1099`.
- No request, os limites do `[Range]` usam `MoneyHelper.MinValue` e `MoneyHelper.MaxValue`. O mínimo é `0.01` quando o valor não pode ser zero, porque um valor menor seria truncado para zero.

## Services, repositories e injeção de dependências

- Services nunca usam o `CashBoxDbContext`. Toda operação com o banco, consulta ou gravação, fica em um repository. As regras de negócio ficam na service.
- Por isso o `CashBox.Api` não referencia o `CashBox.Repository`. Só o `CashBox.Server` referencia os dois, para registrar as dependências.
- Toda service e todo repository tem uma interface com o mesmo nome e o prefixo `I`.
- Services: interface em `CashBox.Commons/Interfaces/Services` e classe em `CashBox.Api/Services`.
- Repositories: interface em `CashBox.Commons/Interfaces/Repositories` e classe em `CashBox.Repository/Repositories`.
- Cada repository cuida de uma entidade. Uma service pode receber mais de um repository.
- O nome das controllers fica no singular, com o nome da entidade: `CategoryController`, `RecurringExpenseController`.
- Controllers e outras services recebem sempre a interface no construtor, nunca a classe concreta. Isso facilita os testes, porque a dependência pode ser trocada por um mock.
- O registro no `Program.cs` liga cada interface à sua classe.
- O comentário `<summary>` dos métodos públicos fica na interface, sem repetir na classe.

Exemplo:

```csharp
public class CategoryRepository(CashBoxDbContext context) : ICategoryRepository

public class CategoryService(ICategoryRepository repository) : ICategoryService

public class CategoryController(ICategoryService service) : ControllerBase

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
```

## Erros da API

- Todo erro da API é devolvido em um JSON padrão, com `message` e `code`.
- `message`: a mensagem em português, que pode ser mostrada na tela.
- `code`: o identificador do erro, em inglês, todo em maiúsculas e com underline no lugar dos espaços.
- O status HTTP continua indicando o tipo do erro: 400, 404, 409 etc.

Exemplo, com status 404:

```json
{
  "message": "Categoria não encontrada.",
  "code": "NOT_FOUND"
}
```

Na validação do request, com status 400, o JSON também tem a lista `errors`, com um item por erro:

```json
{
  "message": "Existem campos inválidos.",
  "code": "VALIDATION_ERROR",
  "errors": [
    { "field": "name", "message": "Informe o nome.", "code": "REQUIRED" }
  ]
}
```

- As classes são `ErrorResponse` e `FieldErrorResponse`, em `CashBox.Commons/Contracts`.
- Nas validações do request, o `ErrorMessage` tem o código e a mensagem separados por `|`: `[Required(ErrorMessage = "REQUIRED|Informe o nome.")]`.
- Os códigos são genéricos, sem o nome da entidade nem do campo: `NOT_FOUND`, `IN_USE`, `REQUIRED`, `TOO_LONG`. Na lista `errors`, o `field` já diz qual campo falhou.
- A controller usa `[ValidationErrorFilter]`, que monta o JSON da validação.

### Validações na service

- As validações de regra de negócio ficam dentro da própria função da service, como `CreateAsync`. A controller não chama uma função de validação antes. As validações simples de campo, como `[Required]`, continuam no request.
- `CreateAsync` e `UpdateAsync` começam com `RequestValidator.Validate(request)`, de `CashBox.Api/Helpers`. Ele executa na service as validações escritas no request (os atributos e o método `Validate`), para valerem também quando a chamada vem de outra service. Não repita essas validações na service.
- Se houver campos inválidos, o `RequestValidator` lança `InvalidRequestException`, com a lista em `Errors`. O JSON é o mesmo da validação do request.
- Em caso de erro, a service lança uma exceção com a mensagem em português: uma já existente ou uma customizada de `CashBox.Commons/Exceptions`, como `NotFoundException` e `AlreadyExistsException`.
- A service só lança a exceção. A controller não usa `try/catch`: o `ErrorHandlingMiddleware`, em `CashBox.Api/Middlewares`, captura e monta o JSON. O status e o `code` vêm da própria exceção.
- Erros inesperados, que não são `CashBoxException`, viram 500 com o code `INTERNAL_ERROR`. O detalhe fica só no log.
- A service valida antes de gravar, para evitar erros do banco. Por exemplo, confere se já existe um registro com o mesmo id ou nome.
- As exceções que cada função lança são documentadas na interface, com `<exception>`.

### Erros do banco no repository

- O repository não conhece erros de negócio. Quem evita ou trata esses erros é a service.
- O repository só converte o erro do banco em uma exceção genérica. Violação de chave única vira `UniqueKeyException`, com os campos da chave em `Fields`. Violação de chave estrangeira, ao criar ou alterar, vira `ForeignKeyException`. Esses erros devem ser evitados ou tratados na service. Se ainda assim ninguém tratar, o middleware devolve 409 só com `message` e `code`.
- O `ValidationErrorFilterAttribute` é só para erros do `ModelState` e dos campos do request. Erros do banco não passam por ele.
- As funções que identificam o erro do banco, como `IsUniqueViolation` e `IsForeignKeyViolation`, ficam em `CashBox.Repository/Helpers/DbUpdateExceptionHelper.cs`.

### Exceções customizadas (`CashBox.Commons/Exceptions`)

- `CashBoxException.cs` tem a `CashBoxException` e as três exceções base, que definem o status da resposta: `BadRequestException` (400), `NotFoundException` (404) e `ConflictException` (409).
- Toda outra exceção customizada herda de uma dessas três, direto ou por meio da `FieldException`, e não define status.
- Toda exceção já tem um `Code` padrão e genérico, como `NOT_FOUND`.
- O `Code` padrão pode ser trocado ao lançar a exceção. Só faça isso se o frontend precisar de um código específico.
- Erros relacionados a um campo herdam de `FieldException`, que é uma `BadRequestException`, e têm a propriedade `Field`, com o nome da propriedade do request. A API converte para o nome do JSON (`Name` vira `name`).
- A `InvalidRequestException` leva vários erros de campo de uma vez. Só o `RequestValidator` lança essa exceção. Para um erro de campo encontrado na service, use uma `FieldException`, como a `InvalidValueException`.
- Quando um campo do request aponta para um registro que não existe, como `CategoryId`, use `ReferenceNotFoundException`, que é uma `FieldException` (400). A `NotFoundException` (404) é só para o registro do endereço chamado, como em `GET /api/categories/{id}`.

```csharp
// Código padrão: NOT_FOUND
throw new NotFoundException("Categoria não encontrada.");

// Código específico
throw new NotFoundException("Categoria não encontrada.", "CATEGORY_NOT_FOUND");

// Erro de campo
throw new InvalidValueException("O nome precisa ter pelo menos uma letra ou número.", nameof(CategoryRequest.Name));

// Campo que aponta para um registro inexistente
throw new ReferenceNotFoundException("Categoria não encontrada.", nameof(RecurringExpenseRequest.CategoryId));
```

## Migrations

- NUNCA crie, altere ou remova migrations por conta própria. Quem roda o comando é a Nayara.
- Quando uma mudança nas entidades ou nas configurações do EF precisar de migration, avise e passe o comando pronto, para rodar na pasta `backend`:

```
dotnet ef migrations add NomeDaMigration -p CashBox.Repository -s CashBox.Server
```
