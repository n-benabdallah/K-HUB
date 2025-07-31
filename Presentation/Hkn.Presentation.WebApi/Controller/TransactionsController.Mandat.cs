using Hkn.Application.Modules.Mandats.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class TransactionsController : ControllerBase
{
    /// <summary>
    /// Ajouter un mandat
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats")]
    [HttpPost]
    [ProducesResponseType(typeof(Mandat), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterMandat([Required][FromBody] CreerMandatCommand command)
    {
        Mandat result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un mandat via son id
    /// </summary>
    /// <param name="mandatId"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats/{mandatId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Mandat), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererMandatId([FromRoute] Guid mandatId)
    {
        Mandat result = await _mediator.Send(new RecupererMandatParIdQuery() { Id = mandatId });
        return Ok(result);
    }

    /// <summary>
    /// Modifier un mandat
    /// </summary>
    /// <param name="mandatId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats/{mandatId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Mandat), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierMandat([FromRoute] Guid mandatId, [Required][FromBody] ModifierMandatCommand command)
    {
        if (command.Mandat.Id != mandatId)
            throw new Exception("Vous devez renseigner un seul identifiant d'un mandat");

        Mandat result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer logiquement un mandat
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Mandat), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerMandat([Required][FromRoute] Guid id)
    {
        SupprimerMandatCommand command = new() { Id = id };

        Mandat result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les mandats
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Mandat>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerMandats([FromQuery] MandatFiltre filtre)
    {
        FiltrerMandatsQuery command = new() { Filtre = filtre };
        List<Mandat> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver un mandat
    /// </summary>
    /// <param name="mandatId"></param>
    /// <returns></returns>
    [Route("api/[controller]/mandats/{mandatId}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(List<Mandat>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverMandat([Required][FromRoute] Guid mandatId)
    {
        DesactiverMandatCommand command = new() { MandatId = mandatId };
        Mandat result = await _mediator.Send(command);

        return Ok(result);
    }
}