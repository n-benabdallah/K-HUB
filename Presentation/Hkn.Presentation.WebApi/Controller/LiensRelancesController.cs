using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class LiensRelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiensRelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLienRelanceId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienRelance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLienRelanceId([FromRoute] Guid id)
    {
        LienRelance result = await _mediator.Send(new RecupererRelanceIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiensRelances/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienRelance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiensRelances([FromQuery] LienRelanceFiltre filtre)
    {
        FiltrerLiensRelancesQuery command = new() { Filtre = filtre };
        List<LienRelance> result = await _mediator.Send(command);

        return Ok(result);
    }
}