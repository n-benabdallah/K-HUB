using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter un numéro de téléphone à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTelephone([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterAgenceTelephoneCommand command)
    {
        if (command.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceTelephones([Required][FromRoute] Guid agenceId, [FromQuery] AgenceTelephoneFiltre filtre)
    {
        if (filtre.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        FiltrerAgenceTelephonesQuery query = new() { Filtre = filtre };
        List<AgenceTelephone> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un téléphone d'une agence via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{telephoneId}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceTelephone([Required][FromRoute] Guid agenceId, [FromRoute] Guid telephoneId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RecupererAgenceTelephoneParIdQuery query = new RecupererAgenceTelephoneParIdQuery() { TelephoneId = telephoneId };
        AgenceTelephone result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un telephone d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{telephoneId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid telephoneId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerAgenceTelephoneCommand command = new() { TelephoneId = telephoneId };
        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier un telephone d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="telephoneId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{telephoneId}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid telephoneId, [Required][FromBody] ModifierAgenceTelephoneCommand command)
    {
        if (command.Telephone.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        if (command.Telephone.Id != telephoneId)
            throw new Exception("Vous devez renseigner un seul identifiant de téléphone");

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer un telephone d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="telephoneId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/telephone/{telephoneId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceTelephone([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid telephoneId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RestaurerAgenceTelephoneCommand command = new() { TelephoneId = telephoneId };
        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les telephones de toutes les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/telephone/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceTelephone>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesTelephones([FromQuery] AgenceTelephoneFiltre filtre)
    {
        FiltrerAgenceTelephonesQuery query = new() { Filtre = filtre };
        List<AgenceTelephone> result = await _mediator.Send(query);

        return Ok(result);
    }
}
