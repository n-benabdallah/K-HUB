using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class ComptaController : ControllerBase
{
    /// <summary>
    /// Creer une quittance-transaction
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions")]
    [HttpPost]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerQuittance_Transaction([Required][FromBody] CreerQuittance_TransactionCommand command)
    {
        Quittance_Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une quittance-transaction via son id
    /// </summary>
    /// <param name="quittanceId"></param>
    /// <param name="transactionId"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/{quittanceId}/{transactionId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererQuittance_Transaction([FromRoute] Guid quittanceId, [FromRoute] Guid transactionId)
    {
        RecupererQuittance_TransactionParIdQuery command = new RecupererQuittance_TransactionParIdQuery() { QuittanceId = quittanceId, TransactionId = transactionId };
        Quittance_Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer une quittance-transaction
    /// </summary>
    /// <param name="quittanceId"></param>
    /// <param name="transactionId"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/{quittanceId}/{transactionId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerQuittance_Transaction([Required][FromRoute] Guid quittanceId, [Required][FromRoute] Guid transactionId)
    {
        SupprimerQuittance_TransactionCommand command = new() { QuittanceId = quittanceId, TransactionId = transactionId };
        Quittance_Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les quittances_transactions
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Quittance_Transaction>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerQuittance_Transactions([FromQuery] Quittance_TransactionFiltre filtre)
    {
        FiltrerQuittances_TransactionsQuery command = new() { Filtre = filtre };
        List<Quittance_Transaction> result = await _mediator.Send(command);

        return Ok(result);
    }
}
