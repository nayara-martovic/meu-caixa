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
- `src/app/features`: uma pasta por funcionalidade, com as páginas dela.

### Onde colocar cada arquivo

- Componentes usados só em uma feature ficam na pasta `components` dela. Se forem usados em mais de uma feature, ficam em `shared/components`.
- Services seguem a quantidade e o uso:
  - Uma só, usada só na feature: fica direto na pasta da feature.
  - Mais de uma, usadas só na feature: ficam na pasta `services` dela.
  - Usada em mais de uma feature: fica em `shared/services`.
- A regra das services vale também para `facades`, `stores`, `helpers`, `interfaces` e `enums`.
- Exceções, que ficam sempre em `shared`, mesmo usadas em uma feature só: os arquivos que chamam a API (`shared/apis`) e as interfaces de domínio (`shared/models`).
- Só crie a pasta quando houver arquivo para ela.

Exemplo:

```
src/app/
├─ shared/
│  ├─ apis/
│  ├─ components/       usados em mais de uma feature
│  ├─ models/
│  └─ services/         usadas em mais de uma feature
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

## Testes

- As descrições dos testes são em português: `it('deve usar o cartão da URL', ...)`. No `describe`, o nome da classe ou da função testada continua como no código.

## Imports

- Para importar de outra pasta, use os atalhos `@core/`, `@shared/` e `@features/`, em vez de `../`: `import { CreditCard } from '@shared/models/credit-card'`.
- Para um arquivo da mesma pasta, use `./`.
- Os atalhos ficam em `paths`, no `tsconfig.json`.
