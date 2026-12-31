# Frontend do MeuCaixa

Angular 22, com Angular Material e Tailwind CSS.

## Como rodar

É preciso ter o Node.js instalado e a API rodando em `http://localhost:5266`. Nesta pasta:

```
npm install
npm start
```

A aplicação abre em `http://localhost:4200`. Em desenvolvimento, as chamadas para `/api` são repassadas para a API pelo proxy do Angular, configurado no `proxy.conf.json`.

Outros comandos: `npm run build` gera a versão de produção, e `npm test` roda os testes.

## Pastas

- `src/app/core`: o que é usado uma vez no app, como o tratamento de erros da API.
- `src/app/shared`: o que é reaproveitado em várias telas.
- `src/app/features`: uma pasta por funcionalidade, com as páginas e as chamadas da API dela.

Para incluir uma página: crie a pasta em `features`, adicione a rota em `app.routes.ts` e o item na lista de `features/home/home.ts`.
