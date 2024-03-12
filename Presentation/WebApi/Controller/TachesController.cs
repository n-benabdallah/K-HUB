using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controller;

[ApiController]
public class TachesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TachesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererTacheId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererTacheId([FromRoute] Guid id)
    {
        Tache result = await _mediator.Send(new RecupererTacheIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/RecupererTacheExterneId/{externeId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererTacheExterneId([FromRoute] Guid externeId)
    {
        Tache result = await _mediator.Send(new RecupererTacheExterneIdQuery() { ExterneId = externeId });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerTaches")]
    [HttpPost]
    [ProducesResponseType(typeof(List<Tache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTaches([FromBody] FiltrerTachesQuery command)
    {
        List<Tache> result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/CreerTache")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTache([Required][FromBody] CreerTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/ModifierTache")]
    [HttpPut]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTache([Required][FromBody] ModifierTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/RestituerTache/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerTache([Required][FromRoute] Guid id)
    {
        RestituerTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);

    }
    [Route("api/[controller]/SupprimerTache/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTache([Required][FromRoute] Guid id)
    {
        SupprimerTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);
    }
}
