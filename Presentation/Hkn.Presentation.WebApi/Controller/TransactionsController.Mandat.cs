using Hkn.Application.Modules.Transactions.Features.Mandats;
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
}
