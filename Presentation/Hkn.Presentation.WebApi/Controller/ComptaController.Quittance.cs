using Hkn.Application.CoucheCompta.Enums;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class ComptaController : ControllerBase
{
    /// <summary>
    /// Creer une quittance
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances")]
    [HttpPost]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerQuittance([FromRoute] Guid echeanceId, [Required][FromBody] CreerQuittanceCommand command)
    {
        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une quittance via son id
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="quittanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances/{quittanceId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererQuittance([FromRoute] Guid echeanceId, [FromRoute] Guid quittanceId)
    {
        RecupererQuittanceParIdQuery command = new RecupererQuittanceParIdQuery() { Id = quittanceId };
        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer logiquement une quittance
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="quittanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerQuittance([FromRoute] Guid echeanceId, [Required][FromRoute] Guid quittanceId)
    {
        SupprimerQuittanceCommand command = new() { QuittanceId = quittanceId };
        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une quittance
    /// </summary>
    /// <param name="quittanceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierQuittance([FromRoute] Guid quittanceId, [Required][FromBody] ModifierQuittanceCommand command)
    {
        if (command.Quittance.Id != quittanceId)
            throw new Exception("Vous devez renseigner un seul identifiant de quittance");

        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Annuler une quittance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}/annuler")]
    [HttpPost]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerQuittance([Required][FromBody] AnnulerQuittanceCommand command)
    {
        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Passer une quittance en impayé
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}/impaye")]
    [HttpPost]
    [ProducesResponseType(typeof(Quittance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PasserQuittanceImpaye([Required][FromBody] PasserQuittanceImpayeCascadeCommand command)
    {
        Quittance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Valider une transaction dans une quittance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}/transactions/{transactionId}")]
    [HttpPost]
    [ProducesResponseType(typeof(Transaction), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ValiderTransactionDansQuittance([Required][FromRoute] ValiderTransactionDansQuittanceCommand command)
    {
        Transaction result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les quittances
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/quittances/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Quittance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerQuittances([FromQuery] QuittanceFiltre filtre)
    {
        FiltrerQuittancesQuery command = new() { Filtre = filtre };
        List<Quittance> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Creer une quittance de type assurance
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances-assurance")]
    [HttpPost]
    [ProducesResponseType(typeof(QuittanceAssurance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerQuittanceAssurance([FromRoute] Guid echeanceId, [Required][FromBody] CreerQuittanceAssuranceCommand command)
    {
        QuittanceAssurance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une quittance de type assurance
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="quittanceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances-assurance/{quittanceId}")]
    [HttpPut]
    [ProducesResponseType(typeof(QuittanceAssurance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierQuittanceAssurance([FromRoute] Guid echeanceId, [FromRoute] Guid quittanceId, [Required][FromBody] ModifierQuittanceAssuranceCommand command)
    {
        if (command.QuittanceAssurance.Id != quittanceId)
            throw new Exception("Vous devez renseigner un seul identifiant de quittance");

        QuittanceAssurance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une quittance de type assurance par son id
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="quittanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittance-assurance/{quittanceId}")]
    [HttpGet]
    [ProducesResponseType(typeof(QuittanceAssurance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererQuittanceAssurance([FromRoute] Guid echeanceId, [FromRoute] Guid quittanceId)
    {
        RecupererQuittanceAssuranceParIdQuery command = new() { Id = quittanceId };
        QuittanceAssurance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// TESTESTESTEST
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/echeances/TEST")]
    [HttpPost]
    [ProducesResponseType(typeof(QuittanceAssurance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Test()
    {
        CreerEcheanceCommand creerEcheanceCommand = new()
        {
            DossierId = Guid.NewGuid(),
            Type = EcheanceType.AssurancePrincipale,
            Nature = EcheanceNature.Paiement,
            //MontantTotal = 1000,
            DebutDate = DateTimeOffset.Now,
            FinDate = DateTimeOffset.Now.AddMonths(1)
        };
        Echeance echeance = await _mediator.Send(creerEcheanceCommand);

        CreerQuittanceAssuranceCommand creerQuittanceCommand1 = new()
        {
            ContratId = echeance.DossierId,
            EcheanceId = echeance.Id,
            Statut = QuittanceStatut.Attente,
            StatutDate = DateTimeOffset.Now,
            Nature = QuittanceNature.Prime,
            ClientSommeTTC = 400,
            CompagnieHT = 0,
            CompagnieTTC = 0,
            HokenCommission = 0,
            CourtierHonoraires = 0
        };
        Quittance quittance1 = await _mediator.Send(creerQuittanceCommand1);

        CreerQuittanceCommand creerQuittanceCommand2 = new()
        {
            ContratId = echeance.DossierId,
            EcheanceId = echeance.Id,
            Statut = QuittanceStatut.Attente,
            StatutDate = DateTimeOffset.Now,
            Type = QuittanceType.Taxes,
            Nature = QuittanceNature.Prime,
            ClientSommeTTC = 300
        };
        Quittance quittance2 = await _mediator.Send(creerQuittanceCommand2);

        CreerQuittanceCommand creerQuittanceCommand3 = new()
        {
            ContratId = echeance.DossierId,
            EcheanceId = echeance.Id,
            Statut = QuittanceStatut.Attente,
            StatutDate = DateTimeOffset.Now,
            Type = QuittanceType.Taxes,
            Nature = QuittanceNature.Prime,
            ClientSommeTTC = 300
        };
        Quittance quittance3 = await _mediator.Send(creerQuittanceCommand3);

        CreerTransactionCBCommand creerTransactionCBCommand1 = new()
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Debit,
            Montant = 500,
            Devise = TransactionDevise.Euro,
            Libelle = "transaction 1",
            HokenRibId = new Guid("DB7E2798-DBDA-4043-52E0-08DDDF001403"),
            ExpirationLienDate = DateTimeOffset.Now.AddMonths(1),
            DossierId = echeance.DossierId
        };
        TransactionCB transactionCB1 = await _mediator.Send(creerTransactionCBCommand1);

        LierTransactionQuittanceCommand creerQuittance_TransactionCommand1 = new()
        {
            DossierId = echeance.DossierId,
            TransactionId = transactionCB1.ModuleId,
            QuittanceId = quittance1.Id
        };
        Quittance_Transaction? qt1 = await _mediator.Send(creerQuittance_TransactionCommand1);

        CreerTransactionCBCommand creerTransactionCBCommand2 = new()
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Debit,
            Montant = 120,
            Devise = TransactionDevise.Euro,
            Libelle = "transaction 2",
            HokenRibId = new Guid("DB7E2798-DBDA-4043-52E0-08DDDF001403"),
            ExpirationLienDate = DateTimeOffset.Now.AddMonths(1),
            DossierId = echeance.DossierId
        };
        TransactionCB transactionCB2 = await _mediator.Send(creerTransactionCBCommand2);

        LierTransactionQuittanceCommand creerQuittance_TransactionCommand2 = new()
        {
            DossierId = echeance.DossierId,
            TransactionId = transactionCB2.ModuleId,
            QuittanceId = quittance2.Id
        };
        Quittance_Transaction? qt2 = await _mediator.Send(creerQuittance_TransactionCommand2);

        CreerTransactionCBCommand creerTransactionCBCommand3 = new()
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Debit,
            Montant = 50,
            Devise = TransactionDevise.Euro,
            Libelle = "transaction 3",
            HokenRibId = new Guid("DB7E2798-DBDA-4043-52E0-08DDDF001403"),
            ExpirationLienDate = DateTimeOffset.Now.AddMonths(1),
            DossierId = echeance.DossierId
        };
        TransactionCB transactionCB3 = await _mediator.Send(creerTransactionCBCommand3);

        LierTransactionQuittanceCommand creerQuittance_TransactionCommand3 = new()
        {
            DossierId = echeance.DossierId,
            TransactionId = transactionCB3.ModuleId,
            QuittanceId = quittance2.Id
        };
        Quittance_Transaction? qt3 = await _mediator.Send(creerQuittance_TransactionCommand3);

        CreerTransactionCBCommand creerTransactionCBCommand4 = new()
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Debit,
            Montant = 60,
            Devise = TransactionDevise.Euro,
            Libelle = "transaction 4",
            HokenRibId = new Guid("DB7E2798-DBDA-4043-52E0-08DDDF001403"),
            ExpirationLienDate = DateTimeOffset.Now.AddMonths(1),
            DossierId = echeance.DossierId
        };
        TransactionCB transactionCB4 = await _mediator.Send(creerTransactionCBCommand4);

        LierTransactionQuittanceCommand creerQuittance_TransactionCommand4 = new()
        {
            DossierId = echeance.DossierId,
            TransactionId = transactionCB4.ModuleId,
            QuittanceId = quittance2.Id
        };
        Quittance_Transaction? qt4 = await _mediator.Send(creerQuittance_TransactionCommand4);

        CreerTransactionCBCommand creerTransactionCBCommand5 = new()
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Debit,
            Montant = 280,
            Devise = TransactionDevise.Euro,
            Libelle = "transaction 5",
            HokenRibId = new Guid("DB7E2798-DBDA-4043-52E0-08DDDF001403"),
            ExpirationLienDate = DateTimeOffset.Now.AddMonths(1),
            DossierId = echeance.DossierId
        };
        TransactionCB transactionCB5 = await _mediator.Send(creerTransactionCBCommand5);

        LierTransactionQuittanceCommand creerQuittance_TransactionCommand5 = new()
        {
            DossierId = echeance.DossierId,
            TransactionId = transactionCB5.ModuleId,
            QuittanceId = quittance3.Id
        };
        Quittance_Transaction? qt5 = await _mediator.Send(creerQuittance_TransactionCommand5);

        return Ok(echeance);
    }
}