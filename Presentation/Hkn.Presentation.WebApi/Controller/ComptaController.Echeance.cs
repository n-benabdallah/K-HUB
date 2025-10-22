using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class ComptaController : ControllerBase
{
    /// <summary>
    /// Creer une echeance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerEcheance([Required][FromBody] CreerEcheanceCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une echeance via son id
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererEcheance([FromRoute] Guid echeanceId)
    {
        RecupererEcheanceParIdQuery command = new RecupererEcheanceParIdQuery() { Id = echeanceId };
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer logiquement une echeance ainsi que ses données (quittances) en cascade
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerEcheanceCascade([Required][FromRoute] Guid echeanceId)
    {
        SupprimerEcheanceCascadeCommand command = new() { EcheanceId = echeanceId };
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une echeance
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierEcheance([FromRoute] Guid echeanceId, [Required][FromBody] ModifierEcheanceCommand command)
    {
        if (command.Echeance.Id != echeanceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'echeance");

        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les echeances
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Echeance>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerEcheances([FromQuery] EcheanceFiltre filtre)
    {
        FiltrerEcheancesQuery command = new() { Filtre = filtre };
        List<Echeance> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Valider une quittance (dans une échéance)
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/quittances/{quittanceId}")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ValiderQuittanceDansEcheance([Required][FromRoute] ValiderQuittanceDansEcheanceCommand command)
    {
        // TODO : vérifier que echeanceId correspond bien à une echeance active qui a une Quittance avec quittanceId comme Id
        //ValiderQuittanceDansEcheanceCommand command = new() { QuittanceId = quittanceId };
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Passer une echeance en impayé
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/impaye")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PasserEcheanceImpaye([Required][FromBody] PasserEcheanceImpayeCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Passer une echeance en bloqué
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/bloquer")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> BloquerEcheance([Required][FromBody] BloquerEcheanceCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Annuler une echeance
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/annuler")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AnnulerEcheance([Required][FromBody] AnnulerEcheanceCascadeCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Mettre en demeure une échéance (MED)
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/med")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MettreEnDemeureEcheance([Required][FromBody] MettreEnDemeureEcheanceCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Suspendre la garantie (SUSP)
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/susp")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SuspendreGarantieEcheance([Required][FromBody] SuspendreGarantieEcheanceCommand command)
    {
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Vérifier le statut d'une échéance et de tous ses composants (quittances, transactions) en cascade
    /// </summary>
    /// <param name="echeanceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/echeances/{echeanceId}/verifier")]
    [HttpPost]
    [ProducesResponseType(typeof(Echeance), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> VerifierStatutsEcheance([Required][FromRoute] Guid echeanceId)
    {
        VerifierStatutsEcheanceCommand command = new() { EcheanceId = echeanceId };
        Echeance result = await _mediator.Send(command);

        return Ok(result);
    }
}