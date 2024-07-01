using Hkn.Application.CoucheCourtiers.Features.Groupements;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter une agence à un groupement (création d'un lien groupement_agence)
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupement/groupement_agence/")]
    [HttpPost]
    [ProducesResponseType(typeof(Groupement_Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerGroupement_Agence([Required][FromBody] CreerGroupement_AgenceCommand command)
    {
        Groupement_Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer définitivement un lien groupement_agence
    /// </summary>
    /// <param name="groupementId"></param>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/groupement_agence/{groupementId}/{agenceId}/")]
    [HttpDelete]
    [ProducesResponseType(typeof(Groupement_Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerGroupement_Agence([Required][FromRoute] Guid groupementId, [Required][FromRoute] Guid agenceId)
    {
        SupprimerGroupement_AgenceCommand command = new SupprimerGroupement_AgenceCommand() { GroupementId = groupementId, AgenceId = agenceId };
        Groupement_Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un lien groupement_agence via son id
    /// </summary>
    /// <param name="groupementId"></param>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/groupements/groupement_agence/{groupementId}/{agenceId}/")]
    [HttpGet]
    [ProducesResponseType(typeof(Groupement_Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererGroupement_Agence([Required][FromRoute] Guid groupementId, [Required][FromRoute] Guid agenceId)
    {
        RecupererGroupement_AgenceParIdQuery command = new RecupererGroupement_AgenceParIdQuery() { GroupementId = groupementId, AgenceId = agenceId };
        Groupement_Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les liens groupement_agence
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/groupements/groupement_agence/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Groupement_Agence>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerGroupement_Agences([FromQuery] Groupement_AgenceFiltre filtre)
    {
        FiltrerGroupements_AgencesQuery query = new() { Filtre = filtre };

        List<Groupement_Agence> result = await _mediator.Send(query);

        return Ok(result);
    }
}
