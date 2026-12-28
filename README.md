# meu-caixa

## Decisões técnicas

### Banco de dados: SQLite

A aplicação roda localmente e usa SQLite como banco de dados. Motivos da escolha:

- É simples.
- O backup é menor.
- O banco não fica conectado à internet.

O arquivo do banco é o `cashbox.db`, criado na pasta `backend/CashBox.Server/db`. Ele guarda dados pessoais e é ignorado pelo Git. O caminho pode ser alterado em `ConnectionStrings:CashBox`, no `appsettings.json`.

### Migrations

Ao iniciar, a aplicação cria o banco, se ele ainda não existir, e aplica sozinha as migrations pendentes. Não é preciso rodar `dotnet ef database update`.

A aplicação não cria migrations. Depois de mudar as entidades ou as configurações do Entity Framework, a migration é criada manualmente, na pasta `backend`:

```
dotnet ef migrations add NomeDaMigration -p CashBox.Repository -s CashBox.Server
```

Na próxima vez que a aplicação iniciar, ela será aplicada ao banco. Antes disso, faça uma cópia do `cashbox.db`, com a aplicação fechada, se ele já tiver dados importantes.
