using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /*
    /// <summary>
    /// Créer une compagnie
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/compagnie/")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerCompagnie([Required][FromBody] CreerCompagnieCommand command)
    {
        AgenceCompagnie result = await _mediator.Send(command);

        return Ok(result);
    }
    */
    /// <summary>
    /// Ajouter une compagnie à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/courtiers/agences/compagnie/ajouter")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCompagnie([Required][FromBody] AjouterAgenceCompagnieCommand command)
    {
        AgenceCompagnie result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une compagnie via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/courtiers/agences/compagnie/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererCompagnie([FromRoute] Guid id)
    {
        AgenceCompagnie result = await _mediator.Send(new RecupererAgenceCompagnieIdQuery() { CompagnieId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les compagnies
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/courtiers/agences/compagnies/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCompagnie>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerCompagnies([FromQuery] AgenceCompagnieFiltre filtre)
    {
        FiltrerAgenceCompagniesQuery query = new() { Filtre = filtre };

        List<AgenceCompagnie> result = await _mediator.Send(query);

        return Ok(result);
    }
}
