using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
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
    [Route("api/[controller]/email")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterEmail([Required][FromBody] AjouterEmailCommand command)
    {
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un email via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererEmail([FromRoute] Guid id)
    {
        AgenceEmail result = await _mediator.Send(new RecupererEmailIdQuery() { EmailId = id });

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerEmail([Required][FromRoute] Guid id)
    {
        SupprimerEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Restituer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}/restituer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerEmail([Required][FromRoute] Guid id)
    {
        RestituerEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }
}
