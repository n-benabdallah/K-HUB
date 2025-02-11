using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    ///// <summary>
    ///// Ajouter un moment clé à une agence
    ///// </summary>
    ///// <param name="command"></param>
    ///// <returns></returns>
    //[Route("api/[controller]/moment-cle")]
    //[HttpPost]
    //[ProducesResponseType(typeof(AgenceMomentCle), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> AjouterMomentCle([Required][FromBody] AjouterMomentCleCommand command)
    //{
    //    AgenceMomentCle result = await _mediator.Send(command);

    //    return Ok(result);
    //}

    /// <summary>
    /// Supprimer un moment clé d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="momentId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/moment-cle/{momentId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceMomentCle), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerMomentCle([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid momentId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerAgenceMomentCleCommand command = new() { MomentCleId = momentId };
        AgenceMomentCle result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les moments clés de toutes les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/moment-cle/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceMomentCle>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerEmails([FromQuery] AgenceMomentCleFiltre filtre)
    {
        FiltrerAgenceMomentsClesQuery query = new() { Filtre = filtre };
        List<AgenceMomentCle> result = await _mediator.Send(query);

        return Ok(result);

    }
}
