using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

[ApiController]
public class CourtiersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CourtiersController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Créer une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agence")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerAgence([Required][FromBody] CreerAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une agence via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agence/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgence([FromRoute] Guid id)
    {
        Agence result = await _mediator.Send(new RecupererAgenceIdQuery() { Id = id });

        return Ok(result);
    }

    ///// <summary>
    ///// Supprimer une agence
    ///// </summary>
    ///// <param name="id"></param>
    ///// <returns></returns>
    //[Route("api/[controller]/agence/{id}")]
    //[HttpDelete]
    //[ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> SupprimerAgence([Required][FromRoute] Guid id)
    //{
    //    SupprimerAgenceCommand command = new() { Id = id };

    //    Agence result = await _mediator.Send(command);

    //    return Ok(result);
    //}

    /// <summary>
    /// Ajouter des coordonnées bancaires à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-bancaires")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCoordonneesBancaires([Required][FromBody] AjouterCoordonneesBancairesCommand command)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer des coordonnées bancaires via leur id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-bancaires/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererCoordonneesBancaires([FromRoute] Guid id)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(new RecupererCoordonneesBancairesIdQuery() { CoordonneesBancairesId = id });

        return Ok(result);
    }

    /// <summary>
    /// Supprimer des coordonnées bancaires 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-bancaires/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerCoordonneesBancaires([Required][FromRoute] Guid id)
    {
        SupprimerCoordonneesBancairesCommand command = new() { CoordoonneesBancairesId = id };

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees bancaires
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-bancaires/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierCoordonneesBancaires([Required][FromBody] ModifierCoordonneesBancairesCommand command)
    {
        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Restituer des coordonnees bancaires
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-bancaires/{id}/restituer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesBancaires), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerCoordonneesBancaires([Required][FromRoute] Guid id)
    {
        RestituerCoordonneesBancairesCommand command = new() { CoordonneesBancairesId = id };

        AgenceCoordonneesBancaires result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter des coordonnées postales à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-postales")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCoordonneesPostales([Required][FromBody] AjouterCoordonneesPostalesCommand command)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer des coordonnées postales via leur id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-postales/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererCoordonneesPostales([FromRoute] Guid id)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(new RecupererCoordonneesPostalesIdQuery() { CoordonneesPostalesId = id });

        return Ok(result);
    }

    /// <summary>
    /// Supprimer des coordonnées postales 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-postales/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerCoordonneesPostales([Required][FromRoute] Guid id)
    {
        SupprimerCoordonneesPostalesCommand command = new() { CoordoonneesPostalesId = id };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier des coordonnees postales
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-postales/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierCoordonneesPostales([Required][FromBody] ModifierCoordonneesPostalesCommand command)
    {
        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Restituer des coordonnees postales
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/coordonnees-postales/{id}/restituer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCoordonneesPostales), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerCoordonneesPostales([Required][FromRoute] Guid id)
    {
        RestituerCoordonneesPostalesCommand command = new() { CoordonneesPostalesId = id };

        AgenceCoordonneesPostales result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter un email à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/email")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterEmail([Required][FromBody] AjouterEmailCommand command)
    {
        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un email via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererEmail([FromRoute] Guid id)
    {
        AgenceEmail result = await _mediator.Send(new RecupererEmailIdQuery() { EmailId = id });

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerEmail([Required][FromRoute] Guid id)
    {
        SupprimerEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Restituer un email
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/email/{id}/restituer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceEmail), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerEmail([Required][FromRoute] Guid id)
    {
        RestituerEmailCommand command = new() { EmailId = id };

        AgenceEmail result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Ajouter un numéro de téléphone à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/telephone")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterTelephone([Required][FromBody] AjouterTelephoneCommand command)
    {
        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer un téléphone via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/telephone/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererTelephone([FromRoute] Guid id)
    {
        AgenceTelephone result = await _mediator.Send(new RecupererTelephoneIdQuery() { TelephoneId = id });

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/telephone/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTelephone([Required][FromRoute] Guid id)
    {
        SupprimerTelephoneCommand command = new() { TelephoneId = id };

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Restituer un telephone
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/telephone/{id}/restituer")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceTelephone), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerTelephone([Required][FromRoute] Guid id)
    {
        RestituerTelephoneCommand command = new() { TelephoneId = id };

        AgenceTelephone result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une compagnie à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/compagnie")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCompagnie([Required][FromBody] AjouterCompagnieCommand command)
    {
        AgenceCompagnie result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter un moment clé à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/moment-cle")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceMomentCle), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterMomentCle([Required][FromBody] AjouterMomentCleCommand command)
    {
        AgenceMomentCle result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer un moment clé
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/moment-cle/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(AgenceMomentCle), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerMomentCle([Required][FromRoute] Guid id)
    {
        SupprimerMomentCleCommand command = new() { MomentCleId = id };

        AgenceMomentCle result = await _mediator.Send(command);

        return Ok(result);

    }
}
