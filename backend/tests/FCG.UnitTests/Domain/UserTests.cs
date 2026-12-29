using FCG.Domain;

namespace FCG.UnitTests.Domain;

public sealed class UserTests
{
    [Fact]
    public void Create_DeveNascerComPerfilUsuarioEAtivo()
    {
        var user = User.Create(Name.Create("Player One"), Email.Create("player@fiap.com.br"), "hash");

        Assert.Equal("Player One", user.Name.Value);
        Assert.Equal(UserRole.User, user.Role);
        Assert.True(user.IsActive);
        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Null(user.UpdatedAt);
    }

    [Fact]
    public void Create_DeveLancarDomainException_QuandoHashDaSenhaVazio()
    {
        Assert.Throws<DomainException>(() => User.Create(Name.Create("Player"), Email.Create("a@fiap.com"), ""));
    }

    [Fact]
    public void Create_DeveLancarDomainException_QuandoPerfilInvalido()
    {
        Assert.Throws<DomainException>(() => User.Create(Name.Create("Player"), Email.Create("a@fiap.com"), "hash", (UserRole)99));
    }

    [Fact]
    public void ChangeRole_DevePromoverParaAdministrador()
    {
        var user = UserBuilder.Create();

        user.ChangeRole(UserRole.Administrator);

        Assert.Equal(UserRole.Administrator, user.Role);
        Assert.NotNull(user.UpdatedAt);
    }

    [Fact]
    public void ChangeRole_DeveLancarDomainException_QuandoPerfilInvalido()
    {
        var user = UserBuilder.Create();

        Assert.Throws<DomainException>(() => user.ChangeRole((UserRole)99));
    }

    [Fact]
    public void Deactivate_DeveDesativarUsuario()
    {
        var user = UserBuilder.Create();

        user.Deactivate();

        Assert.False(user.IsActive);
    }

    [Fact]
    public void Deactivate_DeveLancarDomainException_QuandoJaDesativado()
    {
        var user = UserBuilder.Create();
        user.Deactivate();

        Assert.Throws<DomainException>(() => user.Deactivate());
    }

    [Fact]
    public void Activate_DeveReativarUsuarioDesativado()
    {
        var user = UserBuilder.Create();
        user.Deactivate();

        user.Activate();

        Assert.True(user.IsActive);
    }

    [Fact]
    public void Activate_DeveLancarDomainException_QuandoJaAtivo()
    {
        var user = UserBuilder.Create();

        Assert.Throws<DomainException>(() => user.Activate());
    }

    [Fact]
    public void UpdateProfile_DeveAlterarNomeEEmail()
    {
        var user = UserBuilder.Create();

        user.UpdateProfile(Name.Create("Novo Nome"), Email.Create("novo@fiap.com"));

        Assert.Equal("Novo Nome", user.Name.Value);
        Assert.Equal("novo@fiap.com", user.Email.Value);
        Assert.NotNull(user.UpdatedAt);
    }

    [Fact]
    public void ChangePassword_DeveLancarDomainException_QuandoHashVazio()
    {
        var user = UserBuilder.Create();

        Assert.Throws<DomainException>(() => user.ChangePassword(" "));
    }
}
