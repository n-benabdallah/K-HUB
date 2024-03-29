using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
public class LiensTachesController : ControllerBase
{
    private readonly IMediator _mediator;
    public LiensTachesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLienTacheId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienTache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLienTacheId([FromRoute] Guid id)
    {
        LienTache result = await _mediator.Send(new RecupererTacheIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiensTaches/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienTache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLienTaches([FromQuery] Guid? coucheMetierId, [FromQuery] LienTacheCoucheMetier? coucheMetier, 
        [FromQuery] Guid? createurId, [FromQuery] TacheFiltre? tacheFiltre)
    {
        LienTacheFiltre filtre = new() { CreateurId = createurId, CoucheMetierId = coucheMetierId, CoucheMetier = coucheMetier, TacheFiltre = tacheFiltre };
        FiltrerLiensTachesQuery command = new() { Filtre = filtre };
        List<LienTache> result = await _mediator.Send(command);

        return Ok(result);
    }
}
