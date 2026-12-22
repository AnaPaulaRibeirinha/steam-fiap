# FCG Backend

API inicial da Steam FIAP com .NET 8 e arquitetura em camadas.

## Camadas

- `FCG.Domain`: entidades e regras centrais.
- `FCG.Application`: DTOs e contratos dos serviços.
- `FCG.Infrastructure`: implementações e armazenamento em memória.
- `FCG.Api`: endpoints HTTP e tratamento global de erros.

## Executar

```powershell
dotnet run --project src/FCG.Api/FCG.Api.csproj
```

Use o arquivo [FCG.Api.http](./FCG.Api.http) para testar os endpoints.

## Testes

```powershell
dotnet test tests/FCG.UnitTests/FCG.UnitTests.csproj
```

O armazenamento em memória é intencional nesta primeira etapa. A próxima evolução é trocar `InMemoryStore` por EF Core/PostgreSQL e adicionar migrations.
