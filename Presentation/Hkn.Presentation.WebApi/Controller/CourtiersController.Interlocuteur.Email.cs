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
    public async Task<IActionResult> AjouterEmail([Required][FromBody] AjouterInterlocuteurEmailCommand command)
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
    public async Task<IActionResult> ModifierEmail([Required][FromBody] ModifierInterlocuteurEmailCommand command)
    {
        InterlocuteurEmail result = await _mediator.Send(command);

        return Ok(result);
    }
}
