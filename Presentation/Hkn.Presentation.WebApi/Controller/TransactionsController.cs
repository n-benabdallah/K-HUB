using Hkn.Application.Modules.Transactions.Features;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransactionsController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Créer une transaction
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]")]
    [HttpPost]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransaction([Required][FromBody] CreerTransactionCommand command)
    {
        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une transaction via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererTransactionId([FromRoute] Guid id)
    {
        Transaction result = await _mediator.Send(new RecupererTransactionParIdQuery() { Id = id });
        return Ok(result);
    }

    /// <summary>
    /// Modifier une transaction
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransaction([Required][FromBody] ModifierTransactionCommand command)
    {
        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Annuler une transaction
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/Annuler")]
    [HttpPost]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerTransaction([Required][FromRoute] Guid id)
    {
        AnnulerTransactionCommand command = new() { Id = id };

        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Valider une transaction
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/Valider")]
    [HttpPost]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ValiderTransaction([Required][FromRoute] Guid id)
    {
        ValiderTransactionCommand command = new() { Id = id };

        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer une transaction
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTransaction([Required][FromRoute] Guid id)
    {
        SupprimerTransactionCommand command = new() { Id = id };

        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les transactions
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Transaction>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactions([FromQuery] TransactionFiltre filtre)
    {
        FiltrerTransactionsQuery command = new() { Filtre = filtre };
        List<Transaction> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Créer une transaction CB
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/TransactionCB")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionCB), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransactionCB([Required][FromBody] CreerTransactionCBCommand command)
    {
        TransactionCB result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Vérifier que les transations CB en attente ont bien un lien CB encore actif. 
    /// Les transactions retournées seront celles qui ne sont pas conformes.
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/verifier-liens-CB")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Transaction>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> VerifierLiensCB([FromQuery] VerifierLiensCBActifsQuery command)
    {
        List<Transaction> result = await _mediator.Send(command);
        return Ok(result);
    }
}
