using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un interlocuteur à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterInterlocuteurCommand command)
    {
        if (command.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un interlocuteur d'une agence via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteur([Required][FromRoute] Guid agenceId, [FromRoute] Guid interlocuteurId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RecupererInterlocuteurParIdQuery query = new RecupererInterlocuteurParIdQuery() { Id = interlocuteurId };
        Interlocuteur result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer (logiquement) un interlocuteur d'une agence ainsi que ses données en cascade
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerInterlocuteurCascadeCommand command = new() { Id = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un interlocuteur d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromBody] ModifierInterlocuteurCommand command)
    {
        if (command.Interlocuteur.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        if (command.Interlocuteur.Id != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur'");

        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Remplacer le représentant légal d'une agence par un autre
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/echanger-representant")]
    [HttpPut]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EchangerRepresentantLegal([Required][FromRoute] Guid agenceId, [Required][FromBody] EchangerRepresentantLegalCommand command)
    {
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un interlocuteur d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RestaurerInterlocuteurCascadeCommand command = new() { Id = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Desactiver un interlocuteur d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        DesactiverInterlocuteurCommand command = new() { InterlocuteurId = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Reactiver un interlocuteur d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/reactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(Interlocuteur), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReactiverInterlocuteur([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        ReactiverInterlocuteurCommand command = new() { InterlocuteurId = interlocuteurId };
        Interlocuteur result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les interlocuteurs de toutes les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/filtrer")]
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
}