# FCG Backend

API da FIAP Cloud Games em .NET 8, com Clean Architecture, DDD e Minimal API.

## Camadas

| Projeto | Responsabilidade | Depende de |
| --- | --- | --- |
| `FCG.Domain` | Entidades/agregados, Value Objects, regras de negócio (`DomainException`) e contratos de repositório. | nada |
| `FCG.Application` | Casos de uso (serviços), DTOs de entrada/saída e interfaces de serviços técnicos (`IPasswordHasher`, `ITokenService`). | Domain |
| `FCG.Infrastructure` | EF Core + PostgreSQL, driver MongoDB, repositórios, Unit of Work, hash de senha, geração de JWT e seed. | Application, Domain |
| `FCG.Api` | Minimal API, autenticação JWT, Swagger, middlewares (Correlation ID), tratamento global de erros e logs (Serilog). | Application, Infrastructure |

### Onde fica cada coisa

```text
src/
├── FCG.Domain/
│   ├── Common/          Entity (classe base) e DomainException
│   ├── Entities/        User, Game e Purchase
│   ├── Enums/           UserRole, GameCategory
│   ├── ValueObjects/    Name, Email, Password
│   └── Repositories/    IUserRepository, IGameRepository, IPurchaseRepository
├── FCG.Application/
│   ├── Common/          Exceptions, Interfaces (IUnitOfWork, IPasswordHasher, ITokenService), Security (nomes das claims)
│   ├── Auth/            AuthService + DTOs de login
│   ├── Users/           UserService + DTOs de usuário
│   ├── Games/           Catálogo e desativação lógica
│   ├── Purchases/       Aquisições e histórico
│   └── DependencyInjection.cs
├── FCG.Infrastructure/
│   ├── Persistence/     ApplicationDbContext, Configurations, Repositories, Migrations, Mongo, seed
│   ├── Security/        PasswordHasher (PBKDF2) e JwtTokenService
│   └── DependencyInjection.cs
└── FCG.Api/
    ├── Endpoints/     Auth, Users, Games, Purchases
    ├── Authorization/   Perfis e política AdminOnly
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
- **Persistência**: interface do repositório no Domain, `IUnitOfWork` na Application, implementações na Infrastructure, Fluent API no PostgreSQL e documentos BSON na pasta Mongo.
- **Injeção de dependência**: cada camada registra seus serviços em `DependencyInjection.cs` (`AddApplication()`, `AddInfrastructure()`).
- **Autorização**: `RequireAuthorization()` exige token; `RequireAuthorization(Roles.AdminOnly)` restringe ao administrador; `User.CanAccessUser(id)` libera o próprio dono do recurso ou o admin.
- **Logs estruturados**: use `ILogger<T>` com placeholders (`"Usuário {UserId} criado"`), nunca concatenação. Todo log da requisição leva o `CorrelationId`.

## Persistência híbrida

PostgreSQL mantém Users e Purchases. MongoDB mantém games. A compra consulta o catálogo, registra o preço e usa o índice único de usuário e jogo no PostgreSQL. O histórico permanece após desativar o jogo. Consulte a [ADR 003](../docs/architecture/decisions/ADR-003-persistence.md).

O título gera um slug único normalizado. Títulos como “Ação” e “Acao” colidem e o segundo cadastro retorna 409. O slug continua reservado após a desativação. O valor de compra é retornado em `amount`, com `originalPrice` e `discountAmount`. Promoções ainda não foram implementadas.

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
| Administrator | POST /games, DELETE /games/{id}, GET /purchases/user/{userId} |

O cadastro público atribui User. O login devolve accessToken para uso no botão Authorize do Swagger. A API consulta a conta ao validar o JWT e recusa perfis divergentes ou contas inativas.

## Executar

Use um SDK que reconheça FCG.slnx (por exemplo, SDK 10) e instale o runtime ASP.NET Core 8. Confira com `dotnet --list-runtimes`.

1. Na raiz do monorepo, copie `.env.example` para `.env` ou complete o arquivo existente. Preencha `POSTGRES_PASSWORD`, `MONGO_ROOT_PASSWORD` e `MONGO_APP_PASSWORD` com senhas distintas. Use `openssl rand -hex 24` para gerar cada nova senha. Preserve a senha do PostgreSQL se o volume já existir. Execute `docker compose up -d --wait postgres mongodb`.
2. Configure as variáveis abaixo no processo da API. O Compose lê o .env para o contêiner. O processo iniciado pelo Rider ou dotnet run precisa receber as variáveis separadamente.
3. Em backend, execute `dotnet restore FCG.slnx` e `dotnet run --project src/FCG.Api`. Em desenvolvimento a API aplica as migrations existentes ao iniciar.
4. Abra [Swagger](http://localhost:5013/swagger). Para testar as operações administrativas, faça login com uma conta Administrator.

| Variável | Uso |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Obrigatória. Modelo para os padrões do Compose — `Host=localhost;Port=5432;Database=fcg;Username=fcg;Password=<senha local>` |
| `ConnectionStrings__MongoDb` | Obrigatória. Com os padrões do Compose, use `mongodb://fcg_api:<senha de MONGO_APP_PASSWORD>@localhost:27017/fcg_catalog?authSource=fcg_catalog`. Codifique caracteres reservados da senha na URI. |
| `Database__EnsureCatalogIndexes` | Cria índices de slug, disponibilidade/título/id e categoria durante a inicialização. Padrão true. |
| `Jwt__Key` | Obrigatória. Gere uma chave aleatória por ambiente com `openssl rand -hex 32`. |
| `AdminSeed__Name`, `AdminSeed__Email`, `AdminSeed__Password` | Opcionais. Criam o primeiro administrador quando o inicializador roda e ainda não existe administrador. Remova após o primeiro uso. |
| `Database__ApplyMigrationsOnStartup` | Habilita migrations e seed. Ativo por padrão apenas em desenvolvimento. |
| `Cors__AllowedOrigins__0` | Origem permitida. Em desenvolvimento o padrão é http://localhost:5173. |

O script [mongo-init.js](docker/mongo-init.js) cria o usuário da aplicação com readWrite no catálogo na primeira inicialização de um volume vazio. Para volumes MongoDB existentes, provisione o usuário no banco sem apagar o volume. Reserve a conta root para administração.

Não reutilize segredos que já estiveram no Git. Em bancos existentes, altere também a senha do administrador e a senha do PostgreSQL no próprio banco. Alterar o seed ou o .env não atualiza contas existentes.

Para criar uma migration após mudar o modelo, use dotnet-ef 8 e execute `dotnet ef migrations add NomeDaMudanca --project src/FCG.Infrastructure --startup-project src/FCG.Api --output-dir Persistence/Migrations`.

## Testes

```powershell
dotnet test FCG.slnx
```

- `FCG.UnitTests`: regras do domínio (`Name`, `Email`, `Password`, `User`), casos de uso (`UserService`, `AuthService`) com NSubstitute, hash de senha e JWT. As regras de senha segura foram desenvolvidas com TDD.
- `FCG.IntegrationTests`: pipeline HTTP real com `WebApplicationFactory` (Swagger, CORS, JWT, perfis, validação, compras e Correlation ID). A suíte padrão usa substitutos dos repositórios. O teste híbrido fica marcado como ignorado sem as duas variáveis abaixo.

### Teste de integração com persistência real

Use instâncias descartáveis, separadas do ambiente de desenvolvimento. A conexão PostgreSQL deve apontar para uma base existente com sufixo `_test` e ter permissão de criar bases. A URI MongoDB deve apontar para um nome com o mesmo sufixo, com acesso para criar e remover bases temporárias e authSource explícito se houver autenticação. O usuário restrito do catálogo usado pela API não tem essa permissão global.

Configure `FCG_TEST_POSTGRES` (string Npgsql) e `FCG_TEST_MONGO` (URI MongoDB) no ambiente de teste. Rode `dotnet test FCG.slnx --filter FullyQualifiedName~HybridPersistenceTests`. O teste cria e remove suas próprias bases `fcg_<guid>_test`.
