# Frontend do MeuCaixa

Angular 22, com Angular Material e Tailwind CSS. Código em inglês; textos das telas em português.

## Estilos

- Não use `.css`. Sempre que precisar alterar o estilo de um componente, use um arquivo `.scss` com o mesmo nome dele, na mesma pasta: `home.ts`, `home.html`, `home.scss`.
- O arquivo é ligado no componente com `styleUrl: './home.scss'`. Só crie o arquivo quando houver estilo para escrever.
- Única exceção: `src/styles.css`, que só importa o Tailwind. O Tailwind 4 não funciona com Sass, então esse `@import` precisa ficar em um `.css`. Não escreva outros estilos nele.
- O tema do Angular Material e os estilos globais ficam em `src/material-theme.scss`.
- Para cores e fontes, use as variáveis do tema, como `var(--mat-sys-primary)`, em vez de valores fixos.

## Pastas

- `src/app/core`: o que é usado uma vez no app, como o tratamento de erros da API.
- `src/app/shared`: o que é reaproveitado em várias telas.
- `src/app/features`: uma pasta por funcionalidade, com as páginas e as chamadas da API dela.
- Não crie pastas por tipo de arquivo, como `components`, `services` e `models`.
