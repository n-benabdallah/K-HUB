using Hkn.Application.Modules.Mandats.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class TransactionsController : ControllerBase
{
    /// <summary>
    /// Ajouter un rib
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/rib")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionRib), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTransactionRib([Required][FromBody] CreerTransactionRibCommand command)
    {
        TransactionRib result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un rib via son id
    /// </summary>
    /// <param name="ribId"></param>
    /// <returns></returns>
    [Route("api/[controller]/rib/{ribId}")]
    [HttpGet]
    [ProducesResponseType(typeof(TransactionRib), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererTransactionRibId([FromRoute] Guid ribId)
    {
        TransactionRib result = await _mediator.Send(new RecupererTransactionRibParIdQuery() { Id = ribId });
        return Ok(result);
    }

    /// <summary>
    /// Modifier un rib
    /// </summary>
    /// <param name="ribId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/rib/{ribId}")]
    [HttpPut]
    [ProducesResponseType(typeof(TransactionRib), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransactionRib([FromRoute] Guid ribId, [Required][FromBody] ModifierTransactionRibCommand command)
    {
        if (command.TransactionRib.Id != ribId)
            throw new Exception("Vous devez renseigner un seul identifiant de rib.");

        TransactionRib result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Supprimer logiquement un rib
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/rib/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(TransactionRib), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTransactionRib([Required][FromRoute] Guid id)
    {
        SupprimerTransactionRibCommand command = new() { Id = id };

        TransactionRib result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les rib
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/rib/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TransactionRib>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactionsRib([FromQuery] TransactionRibFiltre filtre)
    {
        FiltrerTransactionsRibQuery command = new() { Filtre = filtre };
        List<TransactionRib> result = await _mediator.Send(command);

        return Ok(result);
    }
}