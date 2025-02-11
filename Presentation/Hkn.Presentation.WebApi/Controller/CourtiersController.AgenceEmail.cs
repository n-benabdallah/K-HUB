using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un email à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgenceEmail([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterAgenceEmailCommand command)
    {
        if (command.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceEmails([Required][FromRoute] Guid agenceId, [FromQuery] AgenceEmailFiltre filtre)
    {
        if (filtre.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        FiltrerAgenceEmailsQuery query = new() { Filtre = filtre };
        List<AgenceEmail> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un email d'une agence via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails/{emailId}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceEmail([Required][FromRoute] Guid agenceId, [FromRoute] Guid emailId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RecupererAgenceEmailParIdQuery query = new RecupererAgenceEmailParIdQuery() { EmailId = emailId };
        AgenceEmail result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails/{emailId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid emailId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerAgenceEmailCommand command = new() { EmailId = emailId };
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un email d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="emailId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails/{emailId}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid emailId, [Required][FromBody] ModifierAgenceEmailCommand command)
    {
        if (command.Email.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        if (command.Email.Id != emailId)
            throw new Exception("Vous devez renseigner un seul identifiant d'email");

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un email d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="emailId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/emails/{emailId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceEmail([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid emailId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RestaurerAgenceEmailCommand command = new() { EmailId = emailId };
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails de toutes les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/emails/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesEmails([FromQuery] AgenceEmailFiltre filtre)
    {
        FiltrerAgenceEmailsQuery query = new() { Filtre = filtre };

        List<AgenceEmail> result = await _mediator.Send(query);

        return Ok(result);
    }
}
