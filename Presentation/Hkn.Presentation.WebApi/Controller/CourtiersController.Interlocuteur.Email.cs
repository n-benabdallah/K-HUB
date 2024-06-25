using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un email à un interlocuteur
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/email")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterInterlocuteurEmail([Required][FromBody] AjouterInterlocuteurEmailCommand command)
    {
        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/email/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteurEmail([Required][FromRoute] Guid id)
    {
        SupprimerInterlocuteurEmailCommand command = new() { EmailId = id };

        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Modifier un email
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/email/{id}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierInterlocuteurEmail([Required][FromBody] ModifierInterlocuteurEmailCommand command)
    {
        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un email via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/email/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteurEmail([FromRoute] Guid id)
    {
        InterlocuteurEmail result = await _mediator.Send(new RecupererInterlocuteurEmailParIdQuery() { EmailId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les emails
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/email/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurEmail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurEmails([FromQuery] InterlocuteurEmailFiltre filtre)
    {
        FiltrerInterlocuteurEmailsQuery query = new() { Filtre = filtre };

        List<InterlocuteurEmail> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/email/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteurEmail([Required][FromRoute] Guid id)
    {
        RestaurerInterlocuteurEmailCommand command = new() { EmailId = id };

        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }
}
