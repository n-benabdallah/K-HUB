using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un numéro de téléphone à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTelephone([Required][FromBody] AjouterAgenceTelephoneCommand command)
    {
        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceTelephone([Required][FromRoute] Guid id)
    {
        SupprimerAgenceTelephoneCommand command = new() { TelephoneId = id };

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un telephone
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceTelephone([Required][FromBody] ModifierAgenceTelephoneCommand command)
    {
        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Récupérer un téléphone via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceTelephone([FromRoute] Guid id)
    {
        AgenceTelephone result = await _mediator.Send(new RecupererAgenceTelephoneParIdQuery() { TelephoneId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceTelephones([FromQuery] AgenceTelephoneFiltre filtre)
    {
        FiltrerAgenceTelephonesQuery query = new() { Filtre = filtre };

        List<AgenceTelephone> result = await _mediator.Send(query);

        return Ok(result);

    }

    /// <summary>
    /// Restaurer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceTelephone([Required][FromRoute] Guid id)
    {
        RestaurerAgenceTelephoneCommand command = new() { TelephoneId = id };

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }
}
