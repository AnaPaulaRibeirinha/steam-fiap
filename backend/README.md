# FCG Backend

API inicial da Steam FIAP com .NET 8 e arquitetura em camadas.

## Camadas

- `FCG.Domain`: entidades e regras centrais.
- `FCG.Application`: DTOs e contratos dos serviços.
- `FCG.Infrastructure`: implementações e armazenamento em memória.
- `FCG.Api`: endpoints HTTP e tratamento global de erros.

## Executar

Na raiz do repositório, copie `.env.example` para `.env` e defina `POSTGRES_PASSWORD`. Depois, suba o PostgreSQL (a API ainda não o utiliza):

```powershell
docker compose up -d
```

Com os valores padrão, o banco e o usuário se chamam `fcg` e a porta é `5432`. Para alterá-los, defina `POSTGRES_DB`, `POSTGRES_USER` ou `POSTGRES_PORT` no `.env`.

Depois, rode a API a partir da pasta `backend`:

```powershell
dotnet run --project src/FCG.Api/FCG.Api.csproj
```

Em desenvolvimento, o Swagger fica em <http://localhost:5013/swagger>. Use o arquivo [FCG.Api.http](./FCG.Api.http) para testar os endpoints.

## Testes

```powershell
dotnet test FCG.slnx
```

O armazenamento em memória é intencional nesta primeira etapa. A próxima evolução é trocar `InMemoryStore` por EF Core/PostgreSQL e adicionar migrations.
