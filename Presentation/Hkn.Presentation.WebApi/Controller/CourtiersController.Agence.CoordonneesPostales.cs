using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    // TODO : tester l'id d'agence sans pour autant doubler les couts (se renseigner sur la bonne méthode à appliquer)
    /// <summary>
    /// Ajouter des coordonnées postales à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgenceCoordonneesPostales([Required][FromBody] AjouterAgenceCoordonneesPostalesCommand command)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer les coordonnées postales d'une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgenceCoordonneesPostales([Required][FromRoute] Guid id)
    {
        SupprimerAgenceCoordonneesPostalesCommand command = new() { CoordoonneesPostalesId = id };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees postales
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgenceCoordonneesPostales([Required][FromBody] ModifierAgenceCoordonneesPostalesCommand command)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Récupérer des coordonnées postales via leur id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgenceCoordonneesPostales([FromRoute] Guid id)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(new RecupererAgenceCoordonneesPostalesParIdQuery() { CoordonneesPostalesId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees postales
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/coordonnees-postales/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<AgenceCoordonneesPostales>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceCoordonneesPostaless([FromQuery] AgenceCoordonneesPostalesFiltre filtre)
    {
        FiltrerAgenceCoordonneesPostalesQuery query = new() { Filtre = filtre };

        List<AgenceCoordonneesPostales> result = await _mediator.Send(query);

        return Ok(result);

    }

    /// <summary>
    /// Restaurer des coordonnees postales
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgenceCoordonneesPostales([Required][FromRoute] Guid id)
    {
        RestaurerAgenceCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = id };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver des coordonnees postales
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/coordonnees-postales/{id}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverAgenceCoordonneesPostales([Required][FromRoute] Guid id)
    {
        DesactiverAgenceCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = id };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }
}
