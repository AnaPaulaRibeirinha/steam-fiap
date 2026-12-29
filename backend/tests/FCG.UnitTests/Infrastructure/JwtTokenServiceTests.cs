using System.IdentityModel.Tokens.Jwt;
using FCG.Application;
using FCG.Domain;
using FCG.Infrastructure;
using Microsoft.Extensions.Options;

namespace FCG.UnitTests.Infrastructure;

public sealed class JwtTokenServiceTests
{
    private readonly JwtTokenService _service = new(Options.Create(new JwtSettings
    {
        Issuer = "FCG.Api",
        Audience = "FCG.Clients",
        Key = "chave-de-teste-com-mais-de-32-caracteres!!",
        ExpirationMinutes = 30
    }));

    [Fact]
    public void Generate_DeveEmitirTokenComClaimsDoUsuario()
    {
        var user = UserBuilder.Create(role: UserRole.Administrator);

        var accessToken = _service.Generate(user);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(accessToken.Token);

        Assert.Equal(user.Id.ToString(), token.Claims.Single(c => c.Type == JwtClaimNames.UserId).Value);
        Assert.Equal(user.Email.Value, token.Claims.Single(c => c.Type == JwtClaimNames.Email).Value);
        Assert.Equal("Administrator", token.Claims.Single(c => c.Type == JwtClaimNames.Role).Value);
        Assert.Equal("FCG.Api", token.Issuer);
        Assert.Contains("FCG.Clients", token.Audiences);
    }

    [Fact]
    public void Generate_DeveExpirarNoTempoConfigurado()
    {
        var before = DateTimeOffset.UtcNow;

        var accessToken = _service.Generate(UserBuilder.Create());

        Assert.InRange(accessToken.ExpiresAt, before.AddMinutes(30), DateTimeOffset.UtcNow.AddMinutes(30));
    }
}
