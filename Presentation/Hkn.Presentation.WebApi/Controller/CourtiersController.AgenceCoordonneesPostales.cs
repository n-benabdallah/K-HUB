using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    // TODO : tester l'id d'agence sans pour autant doubler les couts (se renseigner sur la bonne méthode à appliquer)
    /// <summary>
    /// Ajouter des coordonnées postales à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [Required][FromBody] AjouterAgenceCoordonneesPostalesCommand command)
    {
        if (command.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees postales d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesPostales>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceCoordonneesPostaless([Required][FromRoute] Guid agenceId, [FromQuery] AgenceCoordonneesPostalesFiltre filtre)
    {
        if (filtre.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        FiltrerAgenceCoordonneesPostalesQuery query = new() { Filtre = filtre };

        List<AgenceCoordonneesPostales> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer des coordonnées postales d'une agence via leur id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{coordonneesId}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RecupererAgenceCoordonneesPostalesParIdQuery query = new RecupererAgenceCoordonneesPostalesParIdQuery() { CoordonneesPostalesId = coordonneesId };
        AgenceCoordonneesPostales result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer des coordonnées postales d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{coordonneesId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        SupprimerAgenceCoordonneesPostalesCommand command = new() { CoordoonneesPostalesId = coordonneesId };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees postales d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{coordonneesId}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId, [Required][FromBody] ModifierAgenceCoordonneesPostalesCommand command)
    {
        if (command.CoordonneesPostales.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        if (command.CoordonneesPostales.Id != coordonneesId)
            throw new Exception("Vous devez renseigner un seul identifiant de coordonnées postales");

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer des coordonnees postales d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{coordonneesId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        RestaurerAgenceCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = coordonneesId };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver des coordonnees postales d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="coordonneesId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{coordonneesId}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverAgenceCoordonneesPostales([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid coordonneesId) // TODO : faire une verif sur agenceId (la passer dans la commande et la vérifier ? )
    {
        DesactiverAgenceCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = coordonneesId };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees postales de toutes les agences
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/coordonnees-postales/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesPostales>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgencesCoordonneesPostaless([FromQuery] AgenceCoordonneesPostalesFiltre filtre)
    {
        FiltrerAgenceCoordonneesPostalesQuery query = new() { Filtre = filtre };

        List<AgenceCoordonneesPostales> result = await _mediator.Send(query);

        return Ok(result);
    }
}
