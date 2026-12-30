using System.Net;
using System.Net.Http.Json;

namespace FCG.IntegrationTests;

/// <summary>
/// Testes do pipeline HTTP real (autenticação, validação e middlewares).
/// Não dependem do banco: as requisições são barradas antes de chegar ao repositório.
/// </summary>
public sealed class AuthApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task ListarUsuarios_DeveRetornar401_SemToken()
    {
        var response = await _client.GetAsync("/api/v1/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_DeveRetornar401_ComTokenInvalido()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        request.Headers.Authorization = new("Bearer", "token-invalido");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_DeveRetornar400_QuandoCamposObrigatoriosAusentes()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new { email = "", password = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Cadastro_DeveRetornar400_QuandoEmailInvalido()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", new { name = "Player", email = "invalido", password = "Senha@123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Resposta_DeveConterCorrelationId()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/users");
        request.Headers.Add("X-Correlation-Id", "teste-123");

        var response = await _client.SendAsync(request);

        Assert.Equal("teste-123", response.Headers.GetValues("X-Correlation-Id").Single());
    }

    [Fact]
    public async Task Resposta_DeveGerarNovoCorrelationId_QuandoValorRecebidoForInvalido()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/users");
        request.Headers.TryAddWithoutValidation("X-Correlation-Id", new string('a', 200));

        var response = await _client.SendAsync(request);

        var correlationId = response.Headers.GetValues("X-Correlation-Id").Single();
        Assert.True(Guid.TryParse(correlationId, out _));
    }
}
