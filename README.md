# CityRegistry

Aplicação de console em C# (.NET 10) para cadastro de cidades (CRUD), com persistência em SQLite via Entity Framework Core e testes automatizados com xUnit.

## Funcionalidades

- **Criar cidade** — cadastra nome, estado (UF) e população, com validação dos dados.
- **Listar cidades** — exibe todas as cidades cadastradas, ordenadas por nome.
- **Atualizar cidade** — busca por Id e altera campos individualmente (campos em branco mantêm o valor atual).
- **Excluir cidade** — remove a cidade pelo Id.

Entrada inválida lança `ValidationException`, exibida como mensagem no menu sem encerrar o programa.

## Tecnologias

- .NET 10 (C#)
- Entity Framework Core 10 + SQLite (arquivo `cities.db`, criado automaticamente)
- DataAnnotations para validação
- xUnit + coverlet para testes

## Estrutura

```
CityRegistry/
├── CityRegistry.slnx
├── Directory.Build.props        # Saída de build centralizada em artifacts/
├── src/CityRegistry/
│   ├── Program.cs               # Menu e interação com o usuário
│   ├── Models/City.cs           # Entidade com validações
│   ├── Data/AppDbContext.cs     # DbContext do EF Core (SQLite)
│   └── Services/CityService.cs  # Regras de negócio (CRUD + validação)
└── tests/CityRegistry.Tests/    # Testes (SQLite em memória)
```

## Modelo de dados

| Campo          | Tipo       | Validação                                |
| -------------- | ---------- | ------------------------------------------ |
| `Id`         | `int`    | Chave primária, gerada pelo banco         |
| `Name`       | `string` | Obrigatório, máximo de 100 caracteres    |
| `State`      | `string` | Obrigatório, exatamente 2 caracteres (UF) |
| `Population` | `int`    | Obrigatório, maior que zero               |

## Pré-requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)

## Como usar

```bash
# Executar
dotnet run --project src/CityRegistry

# Testes (com cobertura: adicione --collect:"XPlat Code Coverage")
dotnet test

# Build
dotnet build
```

Para recomeçar do zero, exclua o arquivo `cities.db`.
