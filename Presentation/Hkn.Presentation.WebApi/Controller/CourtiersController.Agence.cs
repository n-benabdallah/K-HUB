using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Ajouter une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterAgence([Required][FromBody] AjouterAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer (logiquement) une agence ainsi que ses données en cascade
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgence([Required][FromRoute] Guid agenceId)
    {
        SupprimerAgenceCascadeCommand command = new() { Id = agenceId };

        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgence([Required][FromBody] ModifierAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une agence via son id
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}")]
    [HttpGet]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererAgence([FromRoute] Guid agenceId)
    {
        Agence result = await _mediator.Send(new RecupererAgenceParIdQuery() { Id = agenceId });

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Agence>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgences([FromQuery] AgenceFiltre filtre)
    {
        FiltrerAgencesQuery query = new() { Filtre = filtre };

        List<Agence> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgence([Required][FromRoute] Guid agenceId)
    {
        RestaurerAgenceCascadeCommand command = new() { Id = agenceId };

        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Suspendre une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/suspendre")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SuspendreAgence([Required][FromRoute] Guid agenceId)
    {
        SuspendreAgenceCommand command = new() { AgenceId = agenceId };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Fermer une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/fermer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FermerAgence([Required][FromRoute] Guid agenceId)
    {
        FermerAgenceCommand command = new() { AgenceId = agenceId };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Radier une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/radier")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RadierAgence([Required][FromRoute] Guid agenceId)
    {
        RadierAgenceCommand command = new() { AgenceId = agenceId };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Activer ou reactiver une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/activer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ActiverAgence([Required][FromRoute] Guid agenceId)
    {
        ActiverAgenceCommand command = new() { AgenceId = agenceId };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une compagnie à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/compagnies/ajouter")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCompagnie([Required][FromBody] AjouterAgenceCompagnieCommand command)
    {
        AgenceCompagnie result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une liste de groupements à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/groupements/")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterGroupementsAgence([Required][FromBody] AjouterGroupementsAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Retirer une liste de groupements à une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/groupements/")]
    [HttpDelete]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RetirerGroupementsAgence([Required][FromBody] RetirerGroupementsAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }
}
