# meu-caixa

Aplicação para organizar finanças pessoais. Roda localmente, no próprio computador.

> Projeto em fase de planejamento. O desenvolvimento ainda não começou.

## Decisões do projeto

### Banco de dados: SQLite

O banco de dados será o **SQLite**, acessado pelo backend em .NET (versão mais atual) com Entity Framework.

Motivos da escolha:

- **Simplicidade:** é um banco simples, adequado a uma aplicação que roda localmente.
- **Backup menor:** o backup dos dados ocupa menos espaço.
- **Sem conexão com a internet:** o banco fica na própria máquina e não é exposto à rede.
