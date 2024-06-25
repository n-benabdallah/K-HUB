using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un numéro de téléphone à un interlocuteur
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/telephone")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTelephone([Required][FromBody] AjouterInterlocuteurTelephoneCommand command)
    {
        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/telephone/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteurTelephone([Required][FromRoute] Guid id)
    {
        SupprimerInterlocuteurTelephoneCommand command = new() { TelephoneId = id };

        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un telephone
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/telephone/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTelephone([Required][FromBody] ModifierInterlocuteurTelephoneCommand command)
    {
        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un téléphone via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/telephone/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteurTelephone([FromRoute] Guid id)
    {
        InterlocuteurTelephone result = await _mediator.Send(new RecupererInterlocuteurTelephoneParIdQuery() { TelephoneId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/telephone/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurTelephones([FromQuery] InterlocuteurTelephoneFiltre filtre)
    {
        FiltrerInterlocuteurTelephonesQuery query = new() { Filtre = filtre };

        List<InterlocuteurTelephone> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/telephone/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteurTelephone([Required][FromRoute] Guid id)
    {
        RestaurerInterlocuteurTelephoneCommand command = new() { TelephoneId = id };

        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }
}
