using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class LiensHangfireRelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiensHangfireRelancesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLienHangfireRelanceIds/{hangfireId}/{moduleId}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienHangfireRelance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLienHangfireRelanceIds([FromRoute] string hangfireId, Guid moduleId)
    {
        RecupererLienHangfireRelanceIdsQuery command = new() { HangfireId = hangfireId, ModuleId = moduleId };
        LienHangfireRelance result = await _mediator.Send(command);

        return Ok(result);
    }
    
    [Route("api/[controller]/FiltrerHangfireRelance/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienHangfireRelance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiensNotes([FromQuery] string? hangfireId, [FromQuery] Guid? moduleId)
    {
        FiltrerLiensHangfireRelancesQuery command = new() { HangfireId = hangfireId, ModuleId = moduleId };
        List<LienHangfireRelance> result = await _mediator.Send(command);

        return Ok(result);
    }
}
