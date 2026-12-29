using FCG.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FCG.Api;

/// <summary>Catálogo de jogos.</summary>
/// <remarks>Convertido do Minimal API sem mudar regras. A evolução (EF Core, domínio rico) fica para a task de Jogos.</remarks>
[ApiController]
[Route("api/games")]
[Authorize]
[Produces("application/json")]
public sealed class GamesController(IGameService gameService) : ControllerBase
{
    /// <summary>Lista os jogos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GameResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GameResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await gameService.GetAllAsync(cancellationToken));

    /// <summary>Busca um jogo pelo id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var game = await gameService.GetByIdAsync(id, cancellationToken);
        return game is null ? NotFound() : Ok(game);
    }

    /// <summary>Cadastra um jogo. Somente administradores.</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Administrator)]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<GameResponse>> Create([FromBody] CreateGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }
}
