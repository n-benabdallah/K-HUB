using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un email à un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterInterlocuteurEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromBody] AjouterInterlocuteurEmailCommand command) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (command.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurEmails([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [FromQuery] InterlocuteurEmailFiltre filtre) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (filtre.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        FiltrerInterlocuteurEmailsQuery query = new() { Filtre = filtre };
        List<InterlocuteurEmail> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un email d'un interlocuteur via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email/{emailId}")]
    [HttpGet]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteurEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid emailId) // TODO : faire une verif sur agenceId et interlocuteurId (la passer dans la commande et la vérifier ? )
    {
        RecupererInterlocuteurEmailParIdQuery query = new RecupererInterlocuteurEmailParIdQuery() { EmailId = emailId };
        InterlocuteurEmail result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email/{emailId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteurEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid emailId) // TODO : faire une verif sur agenceId et interlocuteurId  (la passer dans la commande et la vérifier ? )
    {
        SupprimerInterlocuteurEmailCommand command = new() { EmailId = emailId };
        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Modifier un email d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="emailId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email/{emailId}")]
    [HttpPut]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierInterlocuteurEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid emailId, [Required][FromBody] ModifierInterlocuteurEmailCommand command) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (command.Email.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        if (command.Email.Id != emailId)
            throw new Exception("Vous devez renseigner un seul identifiant d'email");

        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un email d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/email/{emailId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteurEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid emailId) // TODO : faire une verif sur agenceId et interlocuteurId  (la passer dans la commande et la vérifier ? )
    {
        RestaurerInterlocuteurEmailCommand command = new() { EmailId = emailId };
        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails de tous les interlocuteurs
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/email/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteursEmails([FromQuery] InterlocuteurEmailFiltre filtre)
    {
        FiltrerInterlocuteurEmailsQuery query = new() { Filtre = filtre };
        List<InterlocuteurEmail> result = await _mediator.Send(query);

        return Ok(result);
    }
}
