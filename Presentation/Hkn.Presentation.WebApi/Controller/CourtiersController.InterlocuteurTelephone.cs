using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un numéro de téléphone à un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromBody] AjouterInterlocuteurTelephoneCommand command) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (command.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurTelephones([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [FromQuery] InterlocuteurTelephoneFiltre filtre) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (filtre.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        FiltrerInterlocuteurTelephonesQuery query = new() { Filtre = filtre };

        List<InterlocuteurTelephone> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un téléphone d'un interlocuteur via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone/{telephoneId}")]
    [HttpGet]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteurTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [FromRoute] Guid telephoneId)// TODO : faire une verif sur agenceId et interlocuteurId (la passer dans la commande et la vérifier ? )
    {
        RecupererInterlocuteurTelephoneParIdQuery query = new RecupererInterlocuteurTelephoneParIdQuery() { TelephoneId = telephoneId };
        InterlocuteurTelephone result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un telephone d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone/{telephoneId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteurTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid telephoneId) // TODO : faire une verif sur agenceId et interlocuteurId  (la passer dans la commande et la vérifier ? )
    {
        SupprimerInterlocuteurTelephoneCommand command = new() { TelephoneId = telephoneId };
        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un telephone d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="telephoneId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone/{telephoneId}")]
    [HttpPut]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid telephoneId, [Required][FromBody] ModifierInterlocuteurTelephoneCommand command) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        if (command.Telephone.InterlocuteurId != interlocuteurId)
            throw new Exception("Vous devez renseigner un seul identifiant d'interlocuteur");

        if (command.Telephone.Id != telephoneId)
            throw new Exception("Vous devez renseigner un seul identifiant de telephone");

        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un telephone d'un interlocuteur
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="interlocuteurId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs/{interlocuteurId}/telephone/{telephoneId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteurTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [Required][FromRoute] Guid telephoneId) // TODO : faire une verif sur agenceId et interlocuteurId  (la passer dans la commande et la vérifier ? )
    {
        RestaurerInterlocuteurTelephoneCommand command = new() { TelephoneId = telephoneId };
        InterlocuteurTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones de tous les interlocuteurs
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/telephone/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteursTelephones([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid interlocuteurId, [FromQuery] InterlocuteurTelephoneFiltre filtre)
    {
        FiltrerInterlocuteurTelephonesQuery query = new() { Filtre = filtre };
        List<InterlocuteurTelephone> result = await _mediator.Send(query);

        return Ok(result);
    }
}
