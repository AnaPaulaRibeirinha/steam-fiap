using FCG.Application;
using FCG.Domain;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FCG.UnitTests.Application;

public sealed class AuthServiceTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _tokenService.Generate(Arg.Any<User>()).Returns(new AccessToken("token-jwt", DateTimeOffset.UtcNow.AddHours(1)));
        _service = new AuthService(_repository, _hasher, _tokenService, NullLogger<AuthService>.Instance);
    }

    private static LoginRequest Request(string email = "player@fiap.com.br", string password = "Senha@123") =>
        new() { Email = email, Password = password };

    [Fact]
    public async Task LoginAsync_DeveRetornarToken_QuandoCredenciaisValidas()
    {
        var user = UserBuilder.Create();
        _repository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user.PasswordHash, "Senha@123").Returns(true);

        var response = await _service.LoginAsync(Request(), CancellationToken.None);

        Assert.Equal("token-jwt", response.AccessToken);
        Assert.Equal("Bearer", response.TokenType);
        Assert.Equal(user.Id, response.User.Id);
    }

    [Fact]
    public async Task LoginAsync_DeveFalhar_QuandoEmailNaoCadastrado()
    {
        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(Request(), CancellationToken.None));
        _tokenService.DidNotReceive().Generate(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_DeveFalhar_QuandoSenhaIncorreta()
    {
        var user = UserBuilder.Create();
        _repository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user.PasswordHash, Arg.Any<string>()).Returns(false);

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(Request(password: "Errada@1"), CancellationToken.None));
    }

    [Fact]
    public async Task LoginAsync_DeveFalhar_QuandoUsuarioDesativado()
    {
        var user = UserBuilder.Create();
        user.Deactivate();
        _repository.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user.PasswordHash, "Senha@123").Returns(true);

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(Request(), CancellationToken.None));
        _tokenService.DidNotReceive().Generate(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_DeveFalharSemConsultarOBanco_QuandoEmailInvalido()
    {
        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(Request(email: "invalido"), CancellationToken.None));
        await _repository.DidNotReceive().GetByEmailAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>());
    }
}
