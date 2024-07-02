using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Features.Groupements;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Creer un groupement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerGroupement([Required][FromBody] CreerGroupementCommand command)
    {
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer (logiquement) un groupement ainsi que ses données en cascade
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerGroupement([Required][FromRoute] Guid groupementId)
    {
        SupprimerGroupementCommand command = new() { Id = groupementId };

        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un groupement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierGroupement([Required][FromBody] ModifierGroupementCommand command)
    {
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un groupement via son id
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererGroupement([FromRoute] Guid groupementId)
    {
        Groupement result = await _mediator.Send(new RecupererGroupementParIdQuery() { Id = groupementId });

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un groupement
    /// </summary>
    /// <param name="groupementId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/{groupementId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerGroupement([Required][FromRoute] Guid groupementId)
    {
        RestaurerGroupementCommand command = new() { Id = groupementId };

        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une liste d'agences à un groupement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/agences/")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterGroupementsAgence([Required][FromBody] AjouterAgencesGroupementCommand command)
    {
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Retirer une liste d'agences d'un groupement
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/agences/")]
    [HttpDelete]
    [ProducesResponseType(typeof(Groupement), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RetirerGroupementsAgence([Required][FromBody] RetirerAgencesGroupementCommand command)
    {
        Groupement result = await _mediator.Send(command);

        return Ok(result);
    }
}
