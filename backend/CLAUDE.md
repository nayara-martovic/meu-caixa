# Backend do MeuCaixa (CashBox)

## Nomenclatura do banco

O banco é SQLite, acessado com Entity Framework Core.

- Tabelas, colunas, chaves e índices usam `snake_case`, em inglês. Tabelas ficam no singular. Exemplo: `CreditCardTransaction.CategoryId` no código é `credit_card_transaction.category_id` no banco.
- No código C#, classes e propriedades continuam em `PascalCase`.
- O pacote `EFCore.NamingConventions`, ligado no `CashBoxDbContext`, converte colunas, chaves e índices. Não use `HasColumnName` só para isso.
- O nome da tabela é escrito na classe de configuração, já em `snake_case`: `builder.ToTable("credit_card_transaction")`.
- SQL escrito à mão, como em `HasComputedColumnSql`, usa os nomes do banco: `original_amount_cents`, não `OriginalAmountCents`.
- Enums são salvos como texto, com o nome da opção no código: `HasConversion<string>()`.
- Exceção: `PaymentMethod` é salvo em português, com o texto do `EnumMember` de cada opção: `HasConversion(new EnumMemberConverter<PaymentMethod>())`.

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
