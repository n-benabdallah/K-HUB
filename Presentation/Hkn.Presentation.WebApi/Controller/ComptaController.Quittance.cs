using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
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
}