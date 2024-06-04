using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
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
    /// Supprimer un moment clé
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/courtiers/agences/moment-cle/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceMomentCle), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerMomentCle([Required][FromRoute] Guid id)
    {
        SupprimerAgenceMomentCleCommand command = new() { MomentCleId = id };

        AgenceMomentCle result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Filtrer les moments clés
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/courtiers/agences/moment-cle/filter")]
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
