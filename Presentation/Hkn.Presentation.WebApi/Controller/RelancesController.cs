using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class RelancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RelancesController(
        IMediator mediator)
    {  
        _mediator = mediator; 
    }

    [Route("api/[controller]/CreerRelance")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerRelance([Required][FromBody] CreerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/ReprogrammerRelance")]
    [HttpPost]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReprogrammerRelance([Required][FromBody] ReprogrammerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/SupprimerRelance")]
    [HttpDelete]
    [ProducesResponseType(typeof(Relance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerRelance([Required][FromBody] SupprimerRelanceCommand command)
    {
        Relance result = await _mediator.Send(command);

        return Ok(result);
    }
}
