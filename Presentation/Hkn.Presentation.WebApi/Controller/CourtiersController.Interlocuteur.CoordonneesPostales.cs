using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter des coordonnées postales à un interlocuteur
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterInterlocuteurCoordonneesPostales([Required][FromBody] AjouterInterlocuteurCoordonneesPostalesCommand command)
    {
        InterlocuteurCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer les coordonnées postales d'un interlocuteur
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerInterlocuteurCoordonneesPostales([Required][FromRoute] Guid id)
    {
        SupprimerInterlocuteurCoordonneesPostalesCommand command = new() { CoordoonneesPostalesId = id };

        InterlocuteurCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees postales
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierInterlocuteurCoordonneesPostales([Required][FromBody] ModifierInterlocuteurCoordonneesPostalesCommand command)
    {
        InterlocuteurCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer des coordonnées postales via leur id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererInterlocuteurCoordonneesPostales([FromRoute] Guid id)
    {
        InterlocuteurCoordonneesPostales result = await _mediator.Send(new RecupererInterlocuteurCoordonneesPostalesParIdQuery() { CoordonneesPostalesId = id });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les coordonnees postales
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/coordonnees-postales/filter")]
    [HttpGet]
    [ProducesResponseType(typeof(List<InterlocuteurCoordonneesPostales>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerInterlocuteurCoordonneesPostaless([FromQuery] InterlocuteurCoordonneesPostalesFiltre filtre)
    {
        FiltrerInterlocuteurCoordonneesPostalesQuery query = new() { Filtre = filtre };

        List<InterlocuteurCoordonneesPostales> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer des coordonnees postales
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerInterlocuteurCoordonneesPostales([Required][FromRoute] Guid id)
    {
        RestaurerInterlocuteurCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = id };

        InterlocuteurCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Désactiver des coordonnees postales
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/interlocuteurs/{interlocuteurId}/coordonnees-postales/{id}/desactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(InterlocuteurCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DesactiverInterlocuteurCoordonneesPostales([Required][FromRoute] Guid id)
    {
        DesactiverInterlocuteurCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = id };

        InterlocuteurCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }
}