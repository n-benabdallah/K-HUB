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
    /// Ajouter un interlocuteur
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterInterlocuteur([Required][FromBody] AjouterInterlocuteurCommand command)
    {
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer (logiquement) un interlocuteur ainsi que ses données en cascade
    /// </summary>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteur([Required][FromRoute] Guid interlocuteurId)
    {
        SupprimerInterlocuteurCascadeCommand command = new() { Id = interlocuteurId };

        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un interlocuteur
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierInterlocuteur([Required][FromBody] ModifierInterlocuteurCommand command)
    {
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un interlocuteur via son id
    /// </summary>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteur([FromRoute] Guid interlocuteurId)
    {
        Interlocuteur result = await _mediator.Send(new RecupererInterlocuteurParIdQuery() { Id = interlocuteurId });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les interlocuteurs
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Interlocuteur>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurs([FromQuery] InterlocuteurFiltre filtre)
    {
        FiltrerInterlocuteursQuery query = new() { Filtre = filtre };

        List<Interlocuteur> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un interlocuteur
    /// </summary>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteur([Required][FromRoute] Guid interlocuteurId)
    {
        RestaurerInterlocuteurCascadeCommand command = new() { Id = interlocuteurId };

        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Desactiver un interlocuteur
    /// </summary>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverInterlocuteur([Required][FromRoute] Guid interlocuteurId)
    {
        DesactiverInterlocuteurCommand command = new() { InterlocuteurId = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Reactiver un interlocuteur
    /// </summary>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/reactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReactiverInterlocuteur([Required][FromRoute] Guid interlocuteurId)
    {
        ReactiverInterlocuteurCommand command = new() { InterlocuteurId = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }
}