# Estrutura das tabelas

> Status: planejamento. Nada aqui foi implementado ainda.
> Banco: SQLite, acessado com Entity Framework Core.

## Convenções

| Assunto | Regra |
|---|---|
| Chave primária | `Id`, `INTEGER` com autoincremento (`int` no C#). Exceção: `Category`, com `Id` em texto |
| Nomes no banco | snake_case, no singular: `CreditCardTransaction` vira `credit_card_transaction` e `CategoryId` vira `category_id`. Neste documento, tabelas e campos aparecem com o nome do código |
| Dinheiro | Em centavos, `INTEGER` (`long` no C#). R$ 12,34 vira `1234` |
| Sinal do valor | Sempre positivo. Quem diz se soma ou subtrai é a tabela (`Income` ou `Expense`) ou, em `InvestmentTransaction`, o campo `Type` |
| Datas | `TEXT` no formato `AAAA-MM-DD` (`DateOnly` no C#) |
| Data com hora | `TEXT`, em UTC (`DateTime` no C#) |
| Mês da fatura | `TEXT` no formato `AAAA-MM` (`string` no C#), que ordena corretamente. É o mês em que a fatura **vence** |
| Verdadeiro/falso | `INTEGER` 0 ou 1 (`bool` no C#) |
| Enums | `TEXT` em português, sem acentos nem espaços, para o banco ficar legível. O padrão do EF é gravar número, então é preciso configurar a conversão em cada enum. Neste documento, as opções aparecem com o nome do código |

**PK** = chave primária. **FK** = chave estrangeira (vínculo com outra tabela).
Os tamanhos de texto são validados pela aplicação, porque o SQLite não os impõe.

## Nomes em inglês e português

Tabelas e campos ficam em inglês, no código e no banco. As opções dos enums ficam em inglês no código e são salvas em português no banco. Exceção: os tipos de `Investment` ficam em português também no código. As telas, os dados digitados e esta documentação ficam em português.

| Tabela | Em português |
|---|---|
| Category | Categoria |
| Bank | Banco |
| RecurringExpense | Despesa |
| Expense | Saída |
| Income | Entrada |
| CreditCard | Cartão |
| CreditCardTransaction | Gasto do cartão |
| Investment | Investimento |
| InvestmentTransaction | Movimento do investimento |

| Lista | No código | Salvo no banco | Em português |
|---|---|---|---|
| RecurringExpense.Type | Monthly | Mensal | Mensal |
| RecurringExpense.Type | Yearly | Anual | Anual |
| RecurringExpense.Type | Installment | Parcelada | Parcelada |
| PaymentMethod | Credit | Credito | Crédito |
| PaymentMethod | Debit | Debito | Débito |
| PaymentMethod | BankTransfer | ContaPix | Conta/PIX |
| PaymentMethod | AutoDebit | DebitoAutomatico | Débito automático |
| PaymentMethod | Cash | Dinheiro | Dinheiro |
| Investment.Type | CDB | CDB | CDB |
| Investment.Type | Tesouro | Tesouro | Tesouro |
| Investment.Type | Acao | Acao | Ação |
| Investment.Type | FII | FII | Fundo imobiliário |
| InvestmentTransaction.Type | Deposit | Aporte | Aporte |
| InvestmentTransaction.Type | Withdrawal | Resgate | Resgate |

## Diagrama

```mermaid
erDiagram
    Category ||--o{ Expense : classifica
    Category ||--o{ CreditCardTransaction : classifica
    Bank |o--o{ Expense : "sai de"
    Bank |o--o{ Income : "entra em"
    CreditCard |o--o{ Expense : "fatura paga por"
    CreditCard ||--o{ CreditCardTransaction : possui
    Category ||--o{ RecurringExpense : classifica
    Bank |o--o{ RecurringExpense : "debitada em"
    CreditCard |o--o{ RecurringExpense : "cobrada em"
    RecurringExpense |o--o{ Expense : gera
    RecurringExpense |o--o{ CreditCardTransaction : gera
    Investment ||--o{ InvestmentTransaction : possui
```

## Tabelas

### Category (Categoria)

Classifica apenas gastos: saídas e gastos do cartão. Entradas não têm categoria.

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | TEXT | string | Sim | PK | Até 15 caracteres. Gerado a partir do `Name`, não é digitado |
| Name | Nome | TEXT | string | Sim | | Até 15 caracteres, para o `Id` sempre caber. Único, sem diferenciar maiúsculas de minúsculas |
| Notes | Observação | TEXT | string? | Não | | Até 500 caracteres. Informação extra |

**Como o `Id` é gerado:** o `Name` sem acentos, em minúsculas, com os espaços trocados por traço (`-`) e sem outros símbolos. Exemplos: "Alimentação" vira `alimentacao` e "Cartão Fatura" vira `cartao-fatura`.

O `Id` é definido na criação e não muda depois, mesmo que o `Name` seja corrigido, porque as outras tabelas apontam para ele.

### Bank (Banco)

Serve só para anotar de qual banco o dinheiro saiu (ou em qual entrou). O app não controla saldo por banco.

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Name | Nome | TEXT | string | Sim | | Até 60 caracteres. Único, sem diferenciar maiúsculas de minúsculas |
| IsActive | Ativo | INTEGER | bool | Sim | | Padrão: 1 |

### RecurringExpense (Despesa)

Cadastro de contas que se repetem ou são parceladas. Cada cobrança dela vira uma linha em `Expense` ou em `CreditCardTransaction`.

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Description | Descrição | TEXT | string | Sim | | Até 120 caracteres. Único |
| NormalizedDescription | Descrição normalizada | TEXT | string | Sim | | Até 120 caracteres. Gerado pela aplicação: a `Description` em minúsculas e sem acentos |
| Type | Tipo | TEXT | enum | Sim | | `Monthly`, `Yearly` ou `Installment` |
| IsVariableAmount | Valor variável | INTEGER | bool | Sim | | Padrão: 0. Se 1, o valor é uma estimativa e é corrigido em cada cobrança |
| StartDate | Data de início | TEXT | DateOnly | Sim | | Na anual, também define o mês da cobrança |
| EndDate | Data de fim | TEXT | DateOnly? | Não | | Vazio = continua ativa. Depois dessa data, não cria mais cobranças |
| BillingDay | Dia da cobrança | INTEGER | int | Sim | | Dia em que normalmente é cobrada. De 1 a 31. Em mês mais curto, vale o último dia |
| PaymentMethod | Forma de pagamento | TEXT | enum | Sim | | `Credit`, `Debit`, `BankTransfer`, `AutoDebit` ou `Cash` |
| InstallmentCount | Quantidade de parcelas | INTEGER | int? | Só na parcelada | | 1 ou mais. Opcional para mensal e anual |
| InstallmentAmountCents | Valor da parcela (centavos) | INTEGER | long? | Só na parcelada | | Valor de cada parcela. Opcional para mensal e anual |
| AmountCents | Valor (centavos) | INTEGER | long | Sim | | Com parcelas: calculado, `InstallmentCount * InstallmentAmountCents`. Sem parcelas: digitado |
| CategoryId | Categoria | TEXT | string | Sim | FK → Category.Id | Copiada para cada cobrança |
| CreditCardId | Cartão | INTEGER | int? | Só no crédito | FK → CreditCard.Id | Vazio nas outras formas de pagamento |
| BankId | Banco | INTEGER | int? | Não | FK → Bank.Id | Vazio quando `PaymentMethod` é `Credit` ou `Cash` |
| IsActive | Ativo | INTEGER | bool | Sim | | Padrão: 1. Se 0, não cria novas cobranças. As já criadas continuam como estão |

`InstallmentCount` e `InstallmentAmountCents` são preenchidos juntos ou ficam os dois vazios. O cálculo de `AmountCents` é feito pela aplicação, porque uma coluna calculada pelo banco não poderia ser digitada.

### Expense (Saída)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Description | Descrição | TEXT | string | Sim | | Até 120 caracteres |
| OriginalAmountCents | Valor original (centavos) | INTEGER | long | Sim | | Valor sem desconto. Maior que zero |
| DiscountCents | Desconto (centavos) | INTEGER | long | Sim | | Desconto em reais (centavos), não em porcentagem. Padrão: 0. |
| FinalAmountCents | Valor final (centavos) | INTEGER | long | Sim | | Coluna calculada pelo banco: `OriginalAmountCents - DiscountCents`. Não é digitada |
| Date | Data | TEXT | DateOnly | Sim | | |
| IsPaid | Pago | INTEGER | bool | Sim | | Padrão: 0 |
| PaymentMethod | Forma de pagamento | TEXT | enum | Sim | | `Debit`, `BankTransfer`, `AutoDebit` ou `Cash`. Não aceita `Credit`, porque gasto no crédito vai para `CreditCardTransaction` |
| CategoryId | Categoria | TEXT | string | Sim | FK → Category.Id | |
| BankId | Banco | INTEGER | int? | Não | FK → Bank.Id | Banco de onde saiu. Vazio quando `PaymentMethod` é `Cash` |
| CreditCardId | Cartão | INTEGER | int? | Não | FK → CreditCard.Id | Só no pagamento de fatura |
| StatementMonth | Mês da fatura | TEXT | string? | Não | | Só no pagamento de fatura |
| RecurringExpenseId | Despesa | INTEGER | int? | Não | FK → RecurringExpense.Id | Vazio quando é um gasto avulso |
| OccurrenceNumber | Número da cobrança | INTEGER | int? | Não | | Número da cobrança: 1, 2, 3... Preenchido junto com `RecurringExpenseId`, sem repetir na mesma despesa |
| Notes | Observação | TEXT | string? | Não | | Até 500 caracteres |

`CreditCardId` e `StatementMonth` são preenchidos juntos ou ficam os dois vazios.

Saldo e relatórios usam sempre `FinalAmountCents`. No EF, ela é configurada com `HasComputedColumnSql`.

### Income (Entrada)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Description | Descrição | TEXT | string | Sim | | Até 120 caracteres |
| OriginalAmountCents | Valor original (centavos) | INTEGER | long | Sim | | Valor sem desconto. Maior que zero |
| DiscountCents | Desconto (centavos) | INTEGER | long | Sim | | Desconto em reais (centavos), não em porcentagem. Padrão: 0. |
| FinalAmountCents | Valor final (centavos) | INTEGER | long | Sim | | Coluna calculada pelo banco: `OriginalAmountCents - DiscountCents`. Não é digitada |
| Date | Data | TEXT | DateOnly | Sim | | |
| IsReceived | Recebido | INTEGER | bool | Sim | | Padrão: 0 |
| BankId | Banco | INTEGER | int? | Não | FK → Bank.Id | Banco em que entrou. Vazio quando não houve banco |
| Notes | Observação | TEXT | string? | Não | | Até 500 caracteres |

### CreditCard (Cartão)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Name | Nome | TEXT | string | Sim | | Até 60 caracteres |
| CreditLimitCents | Limite do banco (centavos) | INTEGER | long | Sim | | Limite dado pelo banco. Zero ou mais |
| MonthlySpendingGoalCents | Meta de gasto mensal (centavos) | INTEGER | long? | Não | | Máximo que eu quero gastar por mês no cartão. Pode ser ultrapassado. Vazio = sem meta |
| ClosingDay | Dia do fechamento | INTEGER | int | Sim | | De 1 a 31. Em mês mais curto, vale o último dia |
| DueDay | Dia do vencimento | INTEGER | int | Sim | | De 1 a 31. Em mês mais curto, vale o último dia |
| IsActive | Ativo | INTEGER | bool | Sim | | Padrão: 1 |

### CreditCardTransaction (Gasto do cartão)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| CreditCardId | Cartão | INTEGER | int | Sim | FK → CreditCard.Id | |
| CategoryId | Categoria | TEXT | string | Sim | FK → Category.Id |  |
| Description | Descrição | TEXT | string | Sim | | Até 120 caracteres |
| Date | Data | TEXT | DateOnly | Sim | | |
| OriginalAmountCents | Valor original (centavos) | INTEGER | long | Sim | | Valor sem desconto. Maior que zero |
| DiscountCents | Desconto (centavos) | INTEGER | long | Sim | | Desconto em reais (centavos), não em porcentagem. Padrão: 0. |
| FinalAmountCents | Valor final (centavos) | INTEGER | long | Sim | | Coluna calculada pelo banco: `OriginalAmountCents - DiscountCents`. Não é digitada |
| StatementMonth | Mês da fatura | TEXT | string | Sim | | Mês da fatura em que o gasto entra |
| RecurringExpenseId | Despesa | INTEGER | int? | Não | FK → RecurringExpense.Id | Vazio quando é um gasto avulso |
| OccurrenceNumber | Número da cobrança | INTEGER | int? | Não | | Número da cobrança: 1, 2, 3... Preenchido junto com `RecurringExpenseId`, sem repetir na mesma despesa |
| Notes | Observação | TEXT | string? | Não | | Até 500 caracteres |

### Investment (Investimento)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| Name | Nome | TEXT | string | Sim | | Até 80 caracteres |
| Type | Tipo | TEXT | enum | Sim | | `CDB`, `Tesouro`, `Acao`, `FII` |
| Institution | Instituição | TEXT | string | Sim | | Até 80 caracteres |
| CurrentValueCents | Valor atual (centavos) | INTEGER | long | Sim | | Zero ou mais. Informado manualmente |
| UpdatedAt | Atualizado em | TEXT | DateTime | Sim | | Última atualização do valor atual |

### InvestmentTransaction (Movimento do investimento)

| Campo | Em português | SQLite | C# | Obrigatório | Chave | Observação |
|---|---|---|---|---|---|---|
| Id | Identificador | INTEGER | int | Sim | PK | |
| InvestmentId | Investimento | INTEGER | int | Sim | FK → Investment.Id | |
| Type | Tipo | TEXT | enum | Sim | | `Deposit` ou `Withdrawal` |
| AmountCents | Valor (centavos) | INTEGER | long | Sim | | Maior que zero |
| Date | Data | TEXT | DateOnly | Sim | | |

## Vínculos

| De (1) | Para (N) | FK | Vínculo | Ao excluir o "De" |
|---|---|---|---|---|
| Category | Expense | CategoryId | Obrigatório | Bloqueia se estiver em uso |
| Category | CreditCardTransaction | CategoryId | Obrigatório | Bloqueia se estiver em uso |
| Bank | Expense | BankId | Opcional | Bloqueia. Usar `IsActive = 0` |
| Bank | Income | BankId | Opcional | Bloqueia. Usar `IsActive = 0` |
| CreditCard | CreditCardTransaction | CreditCardId | Obrigatório | Bloqueia. Usar `IsActive = 0` |
| CreditCard | Expense | CreditCardId | Opcional | Bloqueia. Usar `IsActive = 0` |
| Category | RecurringExpense | CategoryId | Obrigatório | Bloqueia se estiver em uso |
| CreditCard | RecurringExpense | CreditCardId | Opcional | Bloqueia. Usar `IsActive = 0` |
| Bank | RecurringExpense | BankId | Opcional | Bloqueia. Usar `IsActive = 0` |
| RecurringExpense | Expense | RecurringExpenseId | Opcional | Bloqueia se já houver cobranças. Usar `IsActive = 0` |
| RecurringExpense | CreditCardTransaction | RecurringExpenseId | Opcional | Bloqueia se já houver cobranças. Usar `IsActive = 0` |
| Investment | InvestmentTransaction | InvestmentId | Obrigatório | Exclui os movimentos junto |

Todos os vínculos são de 1 para N: um cartão tem vários gastos em `CreditCardTransaction`, mas cada gasto pertence a um só cartão.

No EF, vínculos obrigatórios excluem em cascata por padrão. Os que bloqueiam precisam ser configurados com `DeleteBehavior.Restrict`.

## Regras de negócio

1. **Fatura:** cada linha de `CreditCardTransaction` é um gasto do cartão. O total da fatura é a soma de `FinalAmountCents` das linhas com o mesmo `CreditCardId` e `StatementMonth`.
2. **Sem contar gasto duas vezes:** nos relatórios por categoria, os gastos do cartão entram por `CreditCardTransaction`. Saídas com `CreditCardId` preenchido (pagamento de fatura) ficam de fora.
3. **Compra parcelada:** vira uma linha de `CreditCardTransaction` por parcela, cada uma no seu `StatementMonth`. Exemplo: uma compra em 3x são 3 linhas, criadas a partir de uma `RecurringExpense` parcelada.
4. **Meta de gasto do cartão:** é comparada com o total da fatura do mês. Passar de `MonthlySpendingGoalCents` só gera um aviso, nunca impede cadastrar o gasto.
5. **Pagamento da fatura:** é uma `Expense` com `CreditCardId`, `StatementMonth` e a categoria "Cartão Fatura" (`cartao-fatura`). A fatura está paga quando essa saída está com `IsPaid = 1`.
6. **Onde a cobrança da despesa é criada:** com `PaymentMethod = Credit`, em `CreditCardTransaction`. Nas outras formas, em `Expense` com `IsPaid = 0` e a mesma `PaymentMethod`. Nunca nas duas, para não contar o gasto duas vezes.
7. **Quando a cobrança é criada:** só para despesas com `IsActive = 1`. Na parcelada, todas de uma vez. Na mensal e na anual, só a do período atual, quando o app é aberto. Se tiverem `InstallmentCount`, param ao chegar nessa quantidade. Se tiverem `EndDate`, param depois dela.
8. **Valor de cada cobrança:** `InstallmentAmountCents` quando houver, senão `AmountCents`. Pode ser corrigido na própria cobrança, sem mudar a despesa.

## Decisões tomadas

- **Bancos sem saldo (26/12/2026):** o app não controla o saldo de cada banco, só registra o banco de cada saída ou entrada. Por isso existe a tabela `Bank`, e não uma tabela `Conta`.
- **Saídas e entradas separadas (26/12/2026):** são duas tabelas, `Expense` e `Income`, no lugar de uma tabela única de lançamentos.
- **Categoria simples (26/12/2026):** só `Id`, `Name` e `Notes`, e entradas não têm categoria.
- **`Id` de categoria em texto (27/12/2026):** gerado a partir do nome, com até 15 caracteres.
- **Desconto (26/12/2026):** `Expense`, `Income` e `CreditCardTransaction` guardam o valor original e o desconto. O valor final é calculado, para os três nunca ficarem divergentes.
- **Dois limites no cartão (26/12/2026):** o limite do banco e uma meta pessoal de gasto mensal, que pode ser ultrapassada.
- **Cartão em uma tabela só (26/12/2026):** `CreditCardTransaction` substitui `CompraCartao` e `Parcela`. Os gastos do cartão têm categoria.
- **Despesas sem tabela de parcelas (27/12/2026):** `RecurringExpense` é o cadastro, e as parcelas são linhas de `Expense` ou `CreditCardTransaction`.
- **Nomes em inglês (27/12/2026):** código e banco em inglês, para não precisar mapear cada nome no EF. As decisões acima foram tomadas com os nomes em português.
- **Formas de pagamento em português no banco (27/12/2026):** `PaymentMethod` usa nomes em inglês no código e salva em português, sem acentos nem espaços.
- **Enums em português no banco (30/12/2026):** todo enum salvo no banco usa texto em português, como `PaymentMethod`. `RecurringExpense.Type` salva `Mensal`, `Anual` e `Parcelada`, e `InvestmentTransaction.Type` salva `Aporte` e `Resgate`.
- **Tipos de investimento em português (27/12/2026):** as opções de `Investment.Type` ficam em português no código e no banco, sem acentos.
- **snake_case no banco (27/12/2026):** tabelas, colunas, chaves e índices usam snake_case, para facilitar o uso do banco em outros lugares. No código, continua PascalCase. O pacote `EFCore.NamingConventions` converte as colunas, chaves e índices, e o nome da tabela fica na classe de configuração. Os valores salvos dos enums não mudam.

## Pontos em aberto

- [x] **Encerrar uma despesa mensal ou anual (decidido em 27/12/2026):** campo `EndDate` opcional em `RecurringExpense`.
- [x] **Gasto em dinheiro vivo (decidido em 27/12/2026):** `PaymentMethod` inclui a opção `Cash`, em `RecurringExpense` e em `Expense`.
- [x] **Aportes e saldo (decidido em 26/12/2026):** manter como está. Aporte não é gasto, então fica só em `InvestmentTransaction` e nunca é lançado também em `Expense` (nem resgate em `Income`). Ele é descontado no cálculo do dinheiro disponível:
  - Disponível = entradas recebidas - saídas pagas - aportes + resgates
  - Patrimônio = disponível + valor atual dos investimentos
  - Se houver uma tela de extrato, criar uma view que junte `Income`, `Expense` e `InvestmentTransaction`.
- [x] **Saldo inicial (decidido em 27/12/2026):** o dinheiro que já existia antes de usar o app é uma `Income` com a descrição "Saldo inicial".
- [x] **Categoria do pagamento de fatura (decidido em 27/12/2026):** existe uma categoria fixa "Cartão Fatura" (`cartao-fatura`), já criada com o banco.
- [x] **`StatementMonth` em `CreditCardTransaction` (decidido em 27/12/2026):** é obrigatório.
- [x] **Como registrar o pagamento da fatura (decidido em 27/12/2026):** por uma `Expense`. Por isso `CreditCardTransaction` não tem o campo `IsPaid`.
- [x] **Tipos de investimento (decidido em 27/12/2026):** por enquanto `CDB`, `Tesouro`, `Acao` e `FII`. Se precisar de mais, adicionar ao enum ou trocar por uma tabela.
