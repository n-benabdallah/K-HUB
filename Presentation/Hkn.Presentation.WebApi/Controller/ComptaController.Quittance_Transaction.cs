using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class ComptaController : ControllerBase
{
    ///// <summary>
    ///// Creer une quittance-transaction
    ///// </summary>
    ///// <param name="command"></param>
    ///// <returns></returns>
    //[Route("api/[controller]/quittances_transactions")]
    //[HttpPost]
    //[ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> CreerQuittance_Transaction([Required][FromBody] CreerQuittance_TransactionCommand command)
    //{
    //    Quittance_Transaction result = await _mediator.Send(command);

    //    return Ok(result);
    //}

    ///// <summary>
    ///// Creer une quittance-transaction
    ///// </summary>
    ///// <param name="command"></param>
    ///// <returns></returns>
    //[Route("api/[controller]/quittances_transactions")]
    //[HttpPost]
    //[ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> CreerQuittance_Transaction([Required][FromBody] LierTransactionQuittanceCommand command)
    //{
    //    Quittance_Transaction? result = await _mediator.Send(command);

    //    return Ok(result);
    //}

    /// <summary>
    /// Lier une transaction à une ou plusieurs quittances
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions")]
    [HttpPost]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LierQuittances_Transaction([Required][FromQuery] Guid dossierId, [Required][FromQuery] Guid transactionId, [Required][FromQuery] List<Guid>quittancesIds)
    {
        LierTransactionQuittancesCommand command = new() { DossierId = dossierId, TransactionId = transactionId, QuittancesId = quittancesIds };

        List<Quittance_Transaction> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une quittance-transaction via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererQuittance_Transaction([FromRoute] Guid id)
    {
        RecupererQuittance_TransactionParIdQuery command = new RecupererQuittance_TransactionParIdQuery() { Id = id };
        Quittance_Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer une quittance-transaction
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerQuittance_Transaction([Required][FromRoute] Guid id)
    {
        SupprimerQuittance_TransactionCommand command = new() { Id = id };
        Quittance_Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une quittance_transaction
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances_transactions/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Quittance_Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierQuittance_Transaction([FromRoute] Guid id, [Required][FromBody] ModifierQuittance_TransactionCommand command)
    {
        if (command.Quittance_Transaction.Id != id)
            throw new Exception("Vous devez renseigner un seul identifiant de quittance_transaction");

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