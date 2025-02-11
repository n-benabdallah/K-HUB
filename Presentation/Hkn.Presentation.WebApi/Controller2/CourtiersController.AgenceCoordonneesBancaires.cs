using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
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
    public async Task<IActionResult> AjouterAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterAgenceCoordonneesBancairesCommand command)
    {
        if (command.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees bancaires d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesBancaires>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [FromQuery] AgenceCoordonneesBancairesFiltre filtre)
    {
        if (filtre.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        FiltrerAgenceCoordonneesBancairesQuery query = new() { Filtre = filtre };
        List<AgenceCoordonneesBancaires> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer des coordonnées bancaires d'une agence via leur id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{coordonneesId}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RecupererAgenceCoordonneesBancairesParIdQuery query = new RecupererAgenceCoordonneesBancairesParIdQuery() { CoordonneesBancairesId = coordonneesId };
        AgenceCoordonneesBancaires result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer des coordonnées bancaires d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{coordonneesId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerAgenceCoordonneesBancairesCommand command = new() { CoordoonneesBancairesId = coordonneesId };
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees bancaires d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{coordonneesId}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId, [Required][FromBody] ModifierAgenceCoordonneesBancairesCommand command)
    {
        if (command.CoordonneesBancaires.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        if (command.CoordonneesBancaires.Id != coordonneesId)
            throw new Exception("Vous devez renseigner un seul identifiant de coordonnées bancaires");

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer des coordonnees bancaires d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{coordonneesId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RestaurerAgenceCoordonneesBancairesCommand command = new() { CoordonneesBancairesId = coordonneesId };
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver des coordonnees bancaires d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-bancaires/{coordonneesId}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverAgenceCoordonneesBancaires([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        DesactiverAgenceCoordonneesBancairesCommand command = new() { CoordonneesBancairesId = coordonneesId };
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees bancaires de toutes les agences
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/coordonnees-bancaires/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesBancaires>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesCoordonneesBancaires([FromQuery] AgenceCoordonneesBancairesFiltre filtre)
    {
        FiltrerAgenceCoordonneesBancairesQuery query = new() { Filtre = filtre };
        List<AgenceCoordonneesBancaires> result = await _mediator.Send(query);

        return Ok(result);
    }
}
