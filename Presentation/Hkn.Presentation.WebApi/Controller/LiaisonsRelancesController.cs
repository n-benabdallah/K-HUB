using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class LiaisonsRelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiaisonsRelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLiaisonRelanceId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LiaisonRelance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonRelanceId([FromRoute] Guid id)
    {
        LiaisonRelance result = await _mediator.Send(new RecupererRelanceIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiaisonsRelances/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LiaisonRelance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiaisonsRelances([FromQuery] LiaisonRelanceFiltre filtre)
    {
        FiltrerLiaisonsRelancesQuery command = new() { Filtre = filtre };
        List<LiaisonRelance> result = await _mediator.Send(command);

        return Ok(result);
    }
}