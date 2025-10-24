using Hkn.Application.Modules.Abonnements.Features.Abonnements;
using Hkn.Application.Modules.Objects.Features.Objects;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public partial class TransactionsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Créer une transaction
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Obsolete]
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
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransaction([Required][FromRoute] Guid id,[Required][FromBody] ModifierTransactionCommand command)
    {        
        if (id != command.Transaction.Id)
            throw new Exception("Vous devez indiquer l'id de la transaction à modifier");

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
    [Obsolete]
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
    /// Supprimer logiquement une transaction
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
    [Route("api/[controller]/transaction-cb")]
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
    /// Modifier une transaction CB
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-cb/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(TransactionCB), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransactionCB( [Required][FromRoute] Guid id,[Required][FromBody] ModifierTransactionCBCommand command)
    {       
        if (id != command.Transaction.Id)
            throw new Exception("Vous devez indiquer l'id de la transaction à modifier");

        TransactionCB result = await _mediator.Send(command);

        return Ok(result);
    }

    /*
    /// <summary>
    /// Vérifier que les transations CB en attente ont bien un lien CB encore actif. 
    /// Les transactions retournées seront celles qui ne sont pas conformes.
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/transaction-cb/verifier-liens-cb")]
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

    /// <summary>
    /// Mettre à jour le statut des transaction CB de la liste en accordance avec leur équivalent dans systempay
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/transaction-cb/update-status")]
    [HttpPost]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MettreAJourTransactions([Required][FromQuery] List<Guid> ids)
    {
        MettreAJourTransactionsCommand command = new() { Ids = ids };

        bool result = await _mediator.Send(command);

        return Ok(result);
    }
    */

    /// <summary>
    /// Vérifier et met à jour le statut de toutes les transactions cb actives.
    /// Les transactions retournées seront celles qui ne sont pas conformes à systempay malgré la mise à jour du statut.
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/transaction-cb/verifier-transactions-cb")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Transaction>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> VerifierPuisMAJTransactionsCB([FromQuery] VerifierPuisMAJTransactionsCBCommand command)
    {
        List<Transaction> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Filtrer les transactions CB
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-cb/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TransactionCB>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactionsCB([FromQuery] TransactionCBFiltre filtre)
    {
        FiltrerTransactionsCBQuery command = new() { Filtre = filtre };
        List<TransactionCB> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Créer une transaction Virement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-virement")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionVirement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransactionVirement([Required][FromBody] CreerTransactionVirementCommand command)
    {
        TransactionVirement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une transaction virement
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-virement/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(TransactionVirement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransactionVirement([Required][FromRoute] Guid id,[Required][FromBody] ModifierTransactionVirementCommand command)
    {        
        if (id != command.Transaction.Id)
            throw new Exception("Vous devez indiquer l'id de la transaction à modifier");

        TransactionVirement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les transactions Virement
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-virement/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TransactionVirement>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactionsVirement([FromQuery] TransactionVirementFiltre filtre)
    {
        FiltrerTransactionsVirementQuery command = new() { Filtre = filtre };
        List<TransactionVirement> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Generer les fichiers xml des virements sepa en attente
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-virement/generer-xml")]
    [HttpPost]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GenererXmlVirementsEnAttente([Required][FromBody] GenererXmlVirementsEnAttenteCommand command)
    {
        bool result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Créer une transaction PrelevementCB
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Obsolete]
    [Route("api/[controller]/transaction-prelevement-cb")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionPrelevementCB), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransactionPrelevementCB([Required][FromBody] CreerTransactionPrelevementCBCommand command)
    {
        TransactionPrelevementCB result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une transaction prelevement cb
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-cb/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(TransactionPrelevementCB), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransactionPrelevementCB([Required][FromRoute] Guid id, [Required][FromBody] ModifierTransactionPrelevementCBCommand command)
    {        
        if (id != command.Transaction.Id)
            throw new Exception("Vous devez indiquer l'id de la transaction à modifier");
        TransactionPrelevementCB result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les transactions PrelevementCB
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-cb/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TransactionPrelevementCB>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactionsPrelevementCB([FromQuery] TransactionPrelevementCBFiltre filtre)
    {
        FiltrerTransactionsPrelevementCBQuery command = new() { Filtre = filtre };
        List<TransactionPrelevementCB> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Creer le premier paiement d'un abonnement (mode prelevement cb)
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/abonnement/premier-paiement")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionPrelevementCB), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerAbonnementPremierPaiement([Required][FromBody] CreerAbonnementPremierPaiementCommand command)
    {
        TransactionPrelevementCB result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Creer un abonnement (mode prelevement cb)
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-cb/{id}/abonnement")]
    [HttpPost]
    [ProducesResponseType(typeof(Abonnement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerAbonnementPaiementRecurrent([Required][FromRoute] Guid id)
    {
        CreerAbonnementPaiementRecurrentCommand command = new() { TransactionId = id };

        Abonnement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un abonnement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/abonnement")]
    [HttpPut]
    [ProducesResponseType(typeof(Abonnement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAbonnement([Required][FromBody] ModifierAbonnementCommand command)
    {
        Abonnement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Annuler un abonnement
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/abonnement/{id}/Annuler")]
    [HttpPost]
    [ProducesResponseType(typeof(Abonnement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerAbonnement([Required][FromRoute] Guid id)
    {
        AnnulerAbonnementCommand command = new() { Id = id };

        Abonnement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer les infos d'une CB à partir de son alias dans systempay
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-cb/cb-infos")]
    [HttpGet]
    [ProducesResponseType(typeof(CBInfos), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCBInfos([FromQuery] RecupererCBInfosQuery command)
    {
        CBInfos result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Créer une transaction PrelevementSepa
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-sepa")]
    [HttpPost]
    [ProducesResponseType(typeof(TransactionPrelevementSepa), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTransactionPrelevementSepa([Required][FromBody] CreerTransactionPrelevementSepaCommand command)
    {
        TransactionPrelevementSepa result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une transaction prelevement sepa
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-sepa/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(TransactionPrelevementSepa), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTransactionPrelevementSepa([Required][FromRoute] Guid id, [Required][FromBody] ModifierTransactionPrelevementSepaCommand command)
    {
        if (id != command.Transaction.Id)
            throw new Exception("Vous devez indiquer l'id de la transaction à modifier");
        TransactionPrelevementSepa result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les transactions PrelevementSepa
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-sepa/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<TransactionPrelevementSepa>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTransactionsPrelevementSepa([FromQuery] TransactionPrelevementSepaFiltre filtre)
    {
        FiltrerTransactionsPrelevementSepaQuery command = new() { Filtre = filtre };
        List<TransactionPrelevementSepa> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Generer les fichiers xml des prelevements sepa en attente
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/transaction-prelevement-sepa/generer-xml")]
    [HttpPost]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GenererXmlPrelevementsEnAttente([Required][FromBody] GenererXmlPrelevementsEnAttenteCommand command)
    {
        bool result = await _mediator.Send(command);

        return Ok(result);
    }
}