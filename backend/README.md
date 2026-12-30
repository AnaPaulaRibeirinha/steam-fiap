# FCG Backend

API da FIAP Cloud Games em .NET 8, com Clean Architecture, DDD e Minimal API.

## Camadas

| Projeto | Responsabilidade | Depende de |
| --- | --- | --- |
| `FCG.Domain` | Entidades/agregados, Value Objects, regras de negócio (`DomainException`) e contratos de repositório. | nada |
| `FCG.Application` | Casos de uso (serviços), DTOs de entrada/saída e interfaces de serviços técnicos (`IPasswordHasher`, `ITokenService`). | Domain |
| `FCG.Infrastructure` | EF Core + PostgreSQL, repositórios, Unit of Work, hash de senha, geração de JWT e seed. | Application, Domain |
| `FCG.Api` | Minimal API, autenticação JWT, Swagger, middlewares (Correlation ID), tratamento global de erros e logs (Serilog). | Application, Infrastructure |

### Onde fica cada coisa

```text
src/
├── FCG.Domain/
│   ├── Common/          Entity (classe base) e DomainException
│   ├── Entities/        Agregados: User (Game e Purchase ainda anêmicos)
│   ├── Enums/           UserRole, GameCategory
│   ├── ValueObjects/    Name, Email, Password
│   └── Repositories/    IUserRepository
├── FCG.Application/
│   ├── Common/          Exceptions, Interfaces (IUnitOfWork, IPasswordHasher, ITokenService), Security (nomes das claims)
│   ├── Auth/            AuthService + DTOs de login
│   ├── Users/           UserService + DTOs de usuário
│   └── DependencyInjection.cs
├── FCG.Infrastructure/
│   ├── Persistence/     ApplicationDbContext, Configurations (Fluent API), Repositories, UnitOfWork, Migrations, seed
│   ├── Security/        PasswordHasher (PBKDF2) e JwtTokenService
│   └── DependencyInjection.cs
└── FCG.Api/
    ├── Endpoints/     Auth, Users, Games, Purchases
    ├── Authorization/   Nomes dos perfis para [Authorize(Roles = ...)]
    ├── ExceptionHandling/ GlobalExceptionHandler (ProblemDetails + log)
    ├── Middlewares/     CorrelationIdMiddleware
    ├── Extensions/      JWT, Swagger e leitura das claims
    └── Program.cs
```

### Padrões para seguir nas próximas tasks

- **Endpoint enxuto**: recebe o DTO, chama o serviço da Application e devolve o status HTTP. Sem regra de negócio.
- **Regra de negócio no domínio**: entidades com `private set`, factory (`User.Create`) e métodos de comportamento (`Deactivate`, `ChangeRole`). Dados com regra própria viram Value Object (`Name`, `Email`, `Password`). Violação de regra lança `DomainException`.
- **Validação em duas camadas**: Data Annotations via ValidateBody<T> nos DTOs (formato) e Value Objects/entidades no domínio (regra).
- **Erros**: lance `DomainException` (400), `NotFoundException` (404), `ConflictException` (409) ou `AuthenticationFailedException` (401). O `GlobalExceptionHandler` converte em `ProblemDetails` e registra o log.
- **Persistência**: interface do repositório no Domain, `IUnitOfWork` na Application, implementações na Infrastructure, mapeamento com `IEntityTypeConfiguration<T>` (Fluent API).
- **Injeção de dependência**: cada camada registra seus serviços em `DependencyInjection.cs` (`AddApplication()`, `AddInfrastructure()`).
- **Autorização**: `RequireAuthorization()` exige token; `RequireAuthorization(Roles.AdminOnly)` restringe ao administrador; `User.CanAccessUser(id)` libera o próprio dono do recurso ou o admin.
- **Logs estruturados**: use `ILogger<T>` com placeholders (`"Usuário {UserId} criado"`), nunca concatenação. Todo log da requisição leva o `CorrelationId`.

> Jogos e compras usam InMemoryStore e são perdidos ao reiniciar. A proteção contra duplicidade concorrente depende da persistência definitiva. Consulte as [decisões de arquitetura](../docs/architecture/decisions/).

## Contratos HTTP

As rotas antigas sem versão foram removidas. Use o prefixo `/api/v1` e os exemplos de [FCG.Api.http](FCG.Api.http).

| Acesso | Rotas relativas ao prefixo |
| --- | --- |
| Público | POST /auth/register, POST /auth/login, GET /games, GET /games/{id} |
| Conta ativa | GET /auth/me, PUT /users/me, PUT /users/me/password |
| Conta ativa | POST /purchases com apenas `gameId`, GET /purchases/me |
| Titular ou administrador | GET /users/{id} |
| Administrator | GET /users, PUT /users/{id}, PATCH /users/{id}/role |
| Administrator | PATCH /users/{id}/status com `{"isActive":false}` ou `true` no campo isActive |
| Administrator | POST /games, GET /purchases/user/{userId} |

O cadastro público atribui User. O login devolve accessToken para uso no botão Authorize do Swagger. A API consulta a conta ao validar o JWT e recusa perfis divergentes ou contas inativas.

## Executar

Use um SDK que reconheça FCG.slnx (por exemplo, SDK 10) e instale o runtime ASP.NET Core 8. Confira com `dotnet --list-runtimes`.

1. Na raiz do monorepo, copie .env.example para .env, escolha uma senha local para POSTGRES_PASSWORD e execute `docker compose up -d postgres`.
2. Configure as variáveis abaixo no processo da API. O Compose lê o .env para o contêiner. O processo iniciado pelo Rider ou dotnet run precisa receber as variáveis separadamente.
3. Em backend, execute `dotnet restore FCG.slnx` e `dotnet run --project src/FCG.Api`. Em desenvolvimento a API aplica as migrations existentes ao iniciar.
4. Abra [Swagger](http://localhost:5013/swagger). Para testar as operações administrativas, faça login com uma conta Administrator.

| Variável | Uso |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Obrigatória. Modelo para os padrões do Compose — `Host=localhost;Port=5432;Database=fcg;Username=fcg;Password=<senha local>` |
| `Jwt__Key` | Obrigatória. Gere uma chave aleatória por ambiente com `openssl rand -hex 32`. |
| `AdminSeed__Name`, `AdminSeed__Email`, `AdminSeed__Password` | Opcionais. Criam o primeiro administrador quando o inicializador roda e ainda não existe administrador. Remova após o primeiro uso. |
| `Database__ApplyMigrationsOnStartup` | Habilita migrations e seed. Ativo por padrão apenas em desenvolvimento. |
| `Cors__AllowedOrigins__0` | Origem permitida. Em desenvolvimento o padrão é http://localhost:5173. |

Não reutilize segredos que já estiveram no Git. Em bancos existentes, altere também a senha do administrador e a senha do PostgreSQL no próprio banco. Alterar o seed ou o .env não atualiza contas existentes.

Para criar uma migration após mudar o modelo, use dotnet-ef 8 e execute `dotnet ef migrations add NomeDaMudanca --project src/FCG.Infrastructure --startup-project src/FCG.Api --output-dir Persistence/Migrations`.

## Testes

```powershell
dotnet test FCG.slnx
```

- `FCG.UnitTests`: regras do domínio (`Name`, `Email`, `Password`, `User`), casos de uso (`UserService`, `AuthService`) com NSubstitute, hash de senha e JWT. As regras de senha segura foram desenvolvidas com TDD.
- `FCG.IntegrationTests`: pipeline HTTP real com `WebApplicationFactory` (Swagger, CORS, JWT, perfis, validação, compras e Correlation ID). Não precisam de banco.
