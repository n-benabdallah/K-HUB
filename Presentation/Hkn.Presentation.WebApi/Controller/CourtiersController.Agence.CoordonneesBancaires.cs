using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter des coordonnées bancaires à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterAgenceCoordonneesBancairesCommand command)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer des coordonnées bancaires 
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid id)
    {
        SupprimerAgenceCoordonneesBancairesCommand command = new() { CoordoonneesBancairesId = id };

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees bancaires
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromBody] ModifierAgenceCoordonneesBancairesCommand command)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Récupérer des coordonnées bancaires via leur id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererCoordonneesBancaires([Required][FromRoute] Guid agenceId, [FromRoute] Guid id)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(new RecupererAgenceCoordonneesBancairesIdQuery() { CoordonneesBancairesId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees bancaires
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesBancaires>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerCoordonneesBancaires([Required][FromRoute] Guid agenceId, [FromQuery] AgenceCoordonneesBancairesFiltre filtre)
    {
        FiltrerAgenceCoordonneesBancairesQuery query = new() { Filtre = filtre };

        List<AgenceCoordonneesBancaires> result = await _mediator.Send(query);

        return Ok(result);

    }

    /// <summary>
    /// Restaurer des coordonnees bancaires
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid id)
    {
        RestaurerAgenceCoordonneesBancairesCommand command = new() { CoordonneesBancairesId = id };

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver des coordonnees bancaires
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{id}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid id)
    {
        DesactiverAgenceCoordonneesBancairesCommand command = new() { CoordonneesBancairesId = id };

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }
}
