# Frontend do MeuCaixa

Angular 22, com Angular Material e Tailwind CSS. Código em inglês; textos das telas em português.

## Estilos

- Não use `.css`. Sempre que precisar alterar o estilo de um componente, use um arquivo `.scss` com o mesmo nome dele, na mesma pasta: `home.ts`, `home.html`, `home.scss`.
- O arquivo é ligado no componente com `styleUrl: './home.scss'`. Só crie o arquivo quando houver estilo para escrever.
- `src/styles.scss`: importa o Tailwind, com `@use 'tailwindcss'`. Não troque por `@import`, que está obsoleto no Sass. O Tailwind 4 não tem suporte oficial ao Sass: ao atualizar o Tailwind ou o Angular, confira se as classes continuam funcionando.
- O tema do Angular Material e os estilos globais ficam em `src/material-theme.scss`.
- Para cores e fontes, use as variáveis do tema, como `var(--mat-sys-primary)`, em vez de valores fixos.

## Pastas

- `src/app/core`: o que é usado uma vez no app, como o tratamento de erros da API.
- `src/app/shared`: o que é usado por mais de uma feature, em pastas por tipo.
- `src/app/shared/apis`: todos os arquivos que chamam a API, um por recurso, como `credit-card-api.ts`. Nunca ficam em `features`, porque podem ser usados por várias páginas.
- `src/app/shared/models`: todas as interfaces de domínio, como `CreditCard` e `Category`, mesmo as usadas em um arquivo só. Interfaces relacionadas podem ficar no mesmo arquivo: `credit-card.ts` tem `CreditCard` e `CreditCardTransaction`.
- `src/app/shared/enums`: os enums com valores da API, como `PaymentMethod`. Enums relacionados podem ficar no mesmo arquivo, como nos models: `recurring-expense.ts` tem `RecurringExpenseType` e `PaymentMethod`.
- `src/app/shared/helpers`: funções que servem para qualquer tela, um arquivo por assunto, como `form-validators.ts` e `iso-date.ts`.
- `src/app/shared/services`: services que servem para qualquer tela, como a `SnackbarService`.
- `src/app/shared/testing`: funções de apoio usadas só pelos testes.
- `src/app/features`: uma pasta por funcionalidade, com as páginas dela.

### Onde colocar cada arquivo

- Componentes usados só em uma feature ficam na pasta `components` dela. Se forem usados em mais de uma feature, ficam em `shared/components`.
- Services seguem a quantidade e o uso:
  - Uma só, usada só na feature: fica direto na pasta da feature.
  - Mais de uma, usadas só na feature: ficam na pasta `services` dela.
  - Usada em mais de uma feature: fica em `shared/services`.
- A regra das services vale também para `facades`, `stores`, `helpers`, `interfaces` e `enums`.
- Exceções, que ficam sempre em `shared`, mesmo usadas em uma feature só: os arquivos que chamam a API (`shared/apis`), as interfaces de domínio (`shared/models`) e os enums com valores da API (`shared/enums`). Services e helpers genéricos, que não dependem da feature, também ficam em `shared` desde o começo.
- Só crie a pasta quando houver arquivo para ela.

Exemplo:

```
src/app/
├─ shared/
│  ├─ apis/
│  ├─ components/       usados em mais de uma feature
│  ├─ enums/
│  ├─ helpers/          genéricos ou usados em mais de uma feature
│  ├─ models/
│  ├─ services/         genéricas ou usadas em mais de uma feature
│  └─ testing/          usadas só nos testes
└─ features/
   └─ credit-cards/
      ├─ components/    usados só em credit-cards
      ├─ services/      quando a feature tem mais de uma
      └─ credit-card-transactions/
```

## Classes

- Toda propriedade e função de uma classe declara a visibilidade. As públicas levam `public` escrito: `public readonly creditCardId = input<string>()`.
- Use `protected` no que só o template usa e `private` no que só a classe usa.
- O `constructor` não precisa de `public`.

## Enums

- Valores fixos da API são enums com texto, e não tipos como `'Credit' | 'Debit'`: `Credit = 'Credit'`. Assim, se a API mudar um valor, só o enum muda.
- No código e nos testes, use sempre o enum, como `PaymentMethod.Credit`, em vez do texto.
- O HTML não usa enum nem compara com o texto dele. A comparação fica em uma função ou `computed` do componente, e o HTML usa só o resultado: `@if (isCredit(expense))`.

## Formulários

- Crie o formulário com `NonNullableFormBuilder`, direto no componente. Não use `any` nem uma service que monte o formulário, porque os campos perdem o tipo.
- Os valores iniciais ficam em uma função `getInitialValues`, que serve para cadastrar e editar. No `group`, cada campo recebe o valor inicial e os validadores.
- No HTML, use sempre os inputs de `shared/components`, e não o `mat-form-field` direto:

  | Componente | Para |
  | --- | --- |
  | `app-string-input` | texto curto |
  | `app-textarea-input` | texto com várias linhas |
  | `app-number-input` | número sem moeda, como o da parcela |
  | `app-money-input` | valor em dinheiro |
  | `app-date-input` | data |
  | `app-month-input` | mês e ano |
  | `app-select-input` | escolha em uma lista |

- Todos recebem `label`, `name`, `control` e, se precisar, `hintMessage`: `<app-date-input label="Data da compra" name="date" [control]="form.controls.date" />`. O `name` é igual ao nome do campo no formulário, e os testes usam ele para achar o campo. A mensagem de erro já vem pronta. Classes de layout, como `sm:col-span-2`, vão na própria tag.
- No `app-select-input`, `keyField` e `valueField` dizem quais campos das opções são a chave e o texto. O padrão é `id` e `name`.
- Um input novo herda de `InputBase<T>`, em que `T` é o tipo do valor, e segue o mesmo HTML dos outros.
- Os validadores ficam em `shared/helpers/form-validators.ts`, em funções que devolvem `ValidatorFn[]`: `requiredStringValidators(120)`, `amountValidators()`, `discountValidators()`, `positiveIntegerValidators()`. Veja se já existe um antes de criar outro.
- `discountValidators` compara com o campo `originalAmount`, que precisa ter esse nome no mesmo formulário.
- As mensagens de erro ficam em `shared/helpers/form-error.ts`:
  - `getValidationMessage(errors)`: o texto do erro de um campo. Os inputs já usam essa função. Uma mensagem nova para qualquer formulário entra aqui, e a de um tipo de campo só fica no input dele, como no `app-month-input`.
  - `applyApiErrors(form, error)`: coloca cada erro da API no campo dele e retorna a mensagem que não pertence a nenhum campo, ou `null`. Mostre esse retorno no formulário.
- Um validador próprio devolve `{ message: 'Texto do erro.' }`.

## Avisos

- Para mostrar um aviso rápido, como o de dados salvos, use a `SnackbarService`: `showSuccess('Transação cadastrada.')`. Não use o `MatSnackBar` direto nos componentes.
- Erros não vão para o aviso: aparecem na própria tela ou no formulário.

## Testes

- As descrições dos testes são em português: `it('deve usar o cartão da URL', ...)`. No `describe`, o nome da classe ou da função testada continua como no código.
- Funções de apoio que servem para qualquer teste ficam em `src/app/shared/testing/test-utils.ts` e recebem o `fixture`: `settle(fixture)`, `field(fixture, 'date')`, `fill(fixture, 'date', '15/12/2026')`. Os campos são encontrados pelo `name` do input, e não pelo `label`, para o teste não depender do texto nem do idioma. Antes de criar uma função no `.spec.ts`, veja se ela já existe lá.
- No `.spec.ts` ficam só as funções que dependem do que ele testa, como a que abre a janela com os dados do teste.
- Não importe nada de `shared/testing` fora dos testes.
- Todo helper tem o seu `.spec.ts`, na mesma pasta. Uma service que só repassa a chamada, como a `SnackbarService`, não precisa.

## Imports

- Para importar de outra pasta, use os atalhos `@core/`, `@shared/` e `@features/`, em vez de `../`: `import { CreditCard } from '@shared/models/credit-card'`.
- Para um arquivo da mesma pasta, use `./`.
- Os atalhos ficam em `paths`, no `tsconfig.json`.
