using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class LiaisonsHangfireRelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiaisonsHangfireRelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLiaisonHangfireRelanceIds/{hangfireId}/{moduleId}")]
    [HttpGet]
    [ProducesResponseType(typeof(LiaisonHangfireRelance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonHangfireRelanceIds([FromRoute] string hangfireId, Guid moduleId)
    {
        RecupererLiaisonHangfireRelanceIdsQuery command = new() { HangfireId = hangfireId, ModuleId = moduleId };
        LiaisonHangfireRelance result = await _mediator.Send(command);

        return Ok(result);
    }
    
    [Route("api/[controller]/FiltrerHangfireRelance/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LiaisonHangfireRelance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiaisonsNotes([FromQuery] string? hangfireId, [FromQuery] Guid? moduleId)
    {
        FiltrerLiaisonsHangfireRelancesQuery command = new() { HangfireId = hangfireId, ModuleId = moduleId };
        List<LiaisonHangfireRelance> result = await _mediator.Send(command);

        return Ok(result);
    }
}
