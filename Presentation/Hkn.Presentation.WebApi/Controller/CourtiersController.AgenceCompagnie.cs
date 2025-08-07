using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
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
    /// Récupérer une compagnie via son id
    /// </summary>
    /// <param name="compagnieId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/compagnies/{compagnieId}")] // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererCompagnie([Required][FromRoute] Guid compagnieId)
    {
        RecupererAgenceCompagnieParIdQuery query = new RecupererAgenceCompagnieParIdQuery() { CompagnieId = compagnieId };
        AgenceCompagnie result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer toutes les compagnies
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/compagnies/filtrer")]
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

    /// <summary>
    /// Filtrer les agences d'une compagnie
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/compagnies/{compagnieId}/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Agence>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesCompagnie([Required][FromRoute] Guid compagnieId, [FromQuery] AgenceFiltre filtre)
    {
        if (filtre.CompagnieId != compagnieId)
            throw new Exception("Vous devez choisir un identifiant de compagnie unique");

        FiltrerAgencesQuery query = new() { Filtre = filtre };

        List<Agence> result = await _mediator.Send(query);

        return Ok(result);
    }
}
