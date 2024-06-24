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
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/email")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgenceEmail([Required][FromBody] AjouterAgenceEmailCommand command)
    {
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/email/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceEmail([Required][FromRoute] Guid id)
    {
        SupprimerAgenceEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Modifier un email
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/email/{id}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceEmail([Required][FromBody] ModifierAgenceEmailCommand command)
    {
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Récupérer un email via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/email/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceEmail([FromRoute] Guid id)
    {
        AgenceEmail result = await _mediator.Send(new RecupererAgenceEmailParIdQuery() { EmailId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/email/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceEmails([FromQuery] AgenceEmailFiltre filtre)
    {
        FiltrerAgenceEmailsQuery query = new() { Filtre = filtre };

        List<AgenceEmail> result = await _mediator.Send(query);

        return Ok(result);

    }

    /// <summary>
    /// Restaurer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/email/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceEmail([Required][FromRoute] Guid id)
    {
        RestaurerAgenceEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }
}
