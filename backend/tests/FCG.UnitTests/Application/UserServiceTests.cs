using FCG.Application;
using FCG.Domain;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FCG.UnitTests.Application;

public sealed class UserServiceTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _hasher.Hash(Arg.Any<string>()).Returns(call => $"hashed:{call.Arg<string>()}");
        _service = new UserService(_repository, _unitOfWork, _hasher, NullLogger<UserService>.Instance);
    }

    private static CreateUserRequest ValidRequest(string email = "player@fiap.com.br", string password = "Senha@123") =>
        new() { Name = "Player One", Email = email, Password = password };

    [Fact]
    public async Task CreateAsync_DeveCadastrarComSenhaEmHashEPerfilUsuario()
    {
        var response = await _service.CreateAsync(ValidRequest(), CancellationToken.None);

        Assert.Equal(UserRole.User, response.Role);
        Assert.Equal("player@fiap.com.br", response.Email);
        await _repository.Received(1).AddAsync(Arg.Is<User>(u => u.PasswordHash == "hashed:Senha@123"), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_DeveLancarConflict_QuandoEmailJaCadastrado()
    {
        _repository.EmailExistsAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(ValidRequest(), CancellationToken.None));
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_DeveLancarDomainException_QuandoSenhaFraca()
    {
        await Assert.ThrowsAsync<DomainException>(() => _service.CreateAsync(ValidRequest(password: "12345678"), CancellationToken.None));
        await _repository.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_DeveLancarDomainException_QuandoEmailInvalido()
    {
        await Assert.ThrowsAsync<DomainException>(() => _service.CreateAsync(ValidRequest(email: "invalido"), CancellationToken.None));
    }

    [Fact]
    public async Task GetByIdAsync_DeveLancarNotFound_QuandoUsuarioNaoExiste()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_DeveLancarConflict_QuandoNovoEmailPertenceAOutroUsuario()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _repository.EmailExistsAsync(Email.Create("outro@fiap.com"), Arg.Any<CancellationToken>()).Returns(true);

        var request = new UpdateUserRequest { Name = "Player", Email = "outro@fiap.com" };

        await Assert.ThrowsAsync<ConflictException>(() => _service.UpdateAsync(user.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_DevePermitirManterOMesmoEmail()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var request = new UpdateUserRequest { Name = "Nome Novo", Email = user.Email.Value };
        var response = await _service.UpdateAsync(user.Id, request, CancellationToken.None);

        Assert.Equal("Nome Novo", response.Name);
        await _repository.DidNotReceive().EmailExistsAsync(Arg.Any<Email>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangePasswordAsync_DeveLancarDomainException_QuandoSenhaAtualNaoConfere()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user.PasswordHash, "Errada@123").Returns(false);

        var request = new ChangePasswordRequest { CurrentPassword = "Errada@123", NewPassword = "Nova@1234" };

        await Assert.ThrowsAsync<DomainException>(() => _service.ChangePasswordAsync(user.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task ChangePasswordAsync_DeveGravarNovoHash_QuandoSenhaAtualConfere()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user.PasswordHash, "Senha@123").Returns(true);

        var request = new ChangePasswordRequest { CurrentPassword = "Senha@123", NewPassword = "Nova@1234" };
        await _service.ChangePasswordAsync(user.Id, request, CancellationToken.None);

        Assert.Equal("hashed:Nova@1234", user.PasswordHash);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeRoleAsync_DevePromoverParaAdministrador()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var response = await _service.ChangeRoleAsync(user.Id, UserRole.Administrator, CancellationToken.None);

        Assert.Equal(UserRole.Administrator, response.Role);
    }

    [Fact]
    public async Task ChangeRoleAsync_DeveLancarDomainException_QuandoRebaixaOUltimoAdministrador()
    {
        var admin = UserBuilder.Create(role: UserRole.Administrator);
        _repository.GetByIdAsync(admin.Id, Arg.Any<CancellationToken>()).Returns(admin);
        _repository.CountActiveAdministratorsAsync(Arg.Any<CancellationToken>()).Returns(1);

        await Assert.ThrowsAsync<DomainException>(() => _service.ChangeRoleAsync(admin.Id, UserRole.User, CancellationToken.None));
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeRoleAsync_DevePermitirRebaixarAdministrador_QuandoExisteOutro()
    {
        var admin = UserBuilder.Create(role: UserRole.Administrator);
        _repository.GetByIdAsync(admin.Id, Arg.Any<CancellationToken>()).Returns(admin);
        _repository.CountActiveAdministratorsAsync(Arg.Any<CancellationToken>()).Returns(2);

        var response = await _service.ChangeRoleAsync(admin.Id, UserRole.User, CancellationToken.None);

        Assert.Equal(UserRole.User, response.Role);
    }

    [Fact]
    public async Task DeactivateAsync_DeveLancarDomainException_QuandoDesativaOUltimoAdministrador()
    {
        var admin = UserBuilder.Create(role: UserRole.Administrator);
        _repository.GetByIdAsync(admin.Id, Arg.Any<CancellationToken>()).Returns(admin);
        _repository.CountActiveAdministratorsAsync(Arg.Any<CancellationToken>()).Returns(1);

        await Assert.ThrowsAsync<DomainException>(() => _service.DeactivateAsync(admin.Id, CancellationToken.None));
        Assert.True(admin.IsActive);
    }

    [Fact]
    public async Task DeactivateAsync_DeveDesativarUsuario()
    {
        var user = UserBuilder.Create();
        _repository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var response = await _service.DeactivateAsync(user.Id, CancellationToken.None);

        Assert.False(response.IsActive);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
