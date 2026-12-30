using System.Text.Json.Serialization;
using FCG.Api;
using FCG.Application;
using FCG.Infrastructure;
using Serilog;

// Logger simples só para registrar falhas durante a inicialização.
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Logs estruturados com Serilog (configuração na seção "Serilog" do appsettings).
    builder.Services.AddSerilog((services, configuration) => configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.ConfigureHttpJsonOptions(options =>
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
        .WithOrigins(origins)
        .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
        .WithHeaders("Authorization", "Content-Type", CorrelationIdMiddleware.HeaderName)
        .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)));

    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddSwaggerDocumentation();

    var app = builder.Build();

    if (app.Configuration.GetValue("Database:ApplyMigrationsOnStartup", false))
        await app.Services.InitializeDatabaseAsync();

    if (app.Configuration.GetValue("Database:EnsureCatalogIndexes", true))
        await app.Services.EnsureCatalogIndexesAsync();

    // Pipeline HTTP: a ordem importa. Cada middleware envolve os que vêm depois dele.
    app.UseMiddleware<CorrelationIdMiddleware>();   // 1. Correlation ID em todos os logs da requisição
    app.UseRequestLogging();                        // 2. Um log por requisição, com o status final da resposta
    app.UseExceptionHandler();                      // 3. Exceções viram ProblemDetails (GlobalExceptionHandler)
    app.UseStatusCodePages();                       // 4. 401/403/404 sem corpo também viram ProblemDetails

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapGet("/", () => Results.Ok(new { name = "FCG API", version = "1.0" })).ExcludeFromDescription();
    app.MapApiEndpoints();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "A API foi encerrada por um erro na inicialização");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
