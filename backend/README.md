# FCG Backend

API da FIAP Cloud Games em .NET 8, com Clean Architecture, DDD e Controllers (MVC).

## Camadas

| Projeto | Responsabilidade | Depende de |
| --- | --- | --- |
| `FCG.Domain` | Entidades/agregados, Value Objects, regras de negócio (`DomainException`) e contratos de repositório. | nada |
| `FCG.Application` | Casos de uso (serviços), DTOs de entrada/saída e interfaces de serviços técnicos (`IPasswordHasher`, `ITokenService`). | Domain |
| `FCG.Infrastructure` | EF Core + PostgreSQL, repositórios, Unit of Work, hash de senha, geração de JWT e seed. | Application, Domain |
| `FCG.Api` | Controllers, autenticação JWT, Swagger, middlewares (Correlation ID), tratamento global de erros e logs (Serilog). | Application, Infrastructure |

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
    ├── Controllers/     Auth, Users, Games, Purchases
    ├── Authorization/   Nomes dos perfis para [Authorize(Roles = ...)]
    ├── ExceptionHandling/ GlobalExceptionHandler (ProblemDetails + log)
    ├── Middlewares/     CorrelationIdMiddleware
    ├── Extensions/      JWT, Swagger e leitura das claims
    └── Program.cs
```

### Padrões para seguir nas próximas tasks

- **Controller enxuto**: recebe o DTO, chama o serviço da Application e devolve o status HTTP. Sem regra de negócio.
- **Regra de negócio no domínio**: entidades com `private set`, factory (`User.Create`) e métodos de comportamento (`Deactivate`, `ChangeRole`). Dados com regra própria viram Value Object (`Name`, `Email`, `Password`). Violação de regra lança `DomainException`.
- **Validação em duas camadas**: Data Annotations nos DTOs (formato) e Value Objects/entidades no domínio (regra).
- **Erros**: lance `DomainException` (400), `NotFoundException` (404), `ConflictException` (409) ou `AuthenticationFailedException` (401). O `GlobalExceptionHandler` converte em `ProblemDetails` e registra o log.
- **Persistência**: interface do repositório no Domain, `IUnitOfWork` na Application, implementações na Infrastructure, mapeamento com `IEntityTypeConfiguration<T>` (Fluent API).
- **Injeção de dependência**: cada camada registra seus serviços em `DependencyInjection.cs` (`AddApplication()`, `AddInfrastructure()`).
- **Autorização**: `[Authorize]` exige token; `[Authorize(Roles = Roles.Administrator)]` restringe ao administrador; `User.CanAccessUser(id)` libera o próprio dono do recurso ou o admin.
- **Logs estruturados**: use `ILogger<T>` com placeholders (`"Usuário {UserId} criado"`), nunca concatenação. Todo log da requisição leva o `CorrelationId`.

> Jogos e Compras foram convertidos para Controllers, mas ainda usam o `InMemoryStore`. A migração deles para o domínio rico + EF Core fica para as tasks de Jogos e Biblioteca.

## Autenticação e perfis

- `POST /api/users` (público): cadastro com nome, e-mail e senha. Todo novo usuário nasce com o perfil `User`.
- `POST /api/auth/login`: devolve o token JWT (`accessToken`). No Swagger, clique em **Authorize** e cole o token.
- Perfis: `User` (acessa a plataforma e a biblioteca) e `Administrator` (cadastra jogos e administra usuários).
- Senha segura: mínimo de 8 caracteres, com letras, números e caracteres especiais. A senha é guardada só como hash (PBKDF2).
- A plataforma sempre mantém pelo menos um administrador ativo: o último admin não pode ser desativado nem rebaixado.
- O primeiro administrador é criado na inicialização a partir da seção `AdminSeed` (em desenvolvimento: `admin@fcg.com` / `Admin@123`).

## Executar

1. Na raiz do repositório, copie `.env.example` para `.env` e suba o PostgreSQL:

   ```powershell
   docker compose up -d
   ```

2. Instale a ferramenta do EF Core (uma vez só):

   ```powershell
   dotnet tool install --global dotnet-ef --version 8.*
   ```

3. Na pasta `backend`, crie uma migration sempre que o modelo mudar (a `InitialCreate` já está no projeto). Exemplo:

   ```powershell
   dotnet ef migrations add NomeDaMudanca --project src/FCG.Infrastructure --startup-project src/FCG.Api --output-dir Persistence/Migrations
   ```

4. Rode a API. Em desenvolvimento, as migrations são aplicadas e o admin inicial é criado automaticamente (`Database:ApplyMigrationsOnStartup`):

   ```powershell
   dotnet run --project src/FCG.Api/FCG.Api.csproj
   ```

O Swagger fica em <http://localhost:5013/swagger>. Use o arquivo [FCG.Api.http](./FCG.Api.http) para testar os endpoints.

### Configuração

| Chave | Descrição |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Conexão com o PostgreSQL (em desenvolvimento, bate com o `docker-compose`). |
| `Jwt:Key` | Chave de assinatura do token, com 32+ caracteres. A de desenvolvimento está no `appsettings.Development.json`; em produção, use variável de ambiente (`Jwt__Key`) ou user-secrets. |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpirationMinutes` | Validação e validade do token. |
| `AdminSeed:Name`, `AdminSeed:Email`, `AdminSeed:Password` | Primeiro administrador. |
| `Database:ApplyMigrationsOnStartup` | Aplica migrations e seed ao iniciar (ligado só em desenvolvimento). |

## Testes

```powershell
dotnet test FCG.slnx
```

- `FCG.UnitTests`: regras do domínio (`Name`, `Email`, `Password`, `User`), casos de uso (`UserService`, `AuthService`) com NSubstitute, hash de senha e JWT. As regras de senha segura foram desenvolvidas com TDD.
- `FCG.IntegrationTests`: pipeline HTTP real com `WebApplicationFactory` (401 sem token, 400 em dados inválidos, Correlation ID). Não precisam de banco.
