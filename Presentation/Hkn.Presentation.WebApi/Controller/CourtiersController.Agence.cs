using Hkn.Application.CoucheCourtiers.Features.Agences;
using Hkn.Application.CoucheCourtiers.Features.Groupements;
using Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using Hkn.Application.CoucheCourtiers.Models.Interlocuteurs;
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
    [Route("api/[controller]/agences")]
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
    /// Filtrer les agences
    /// </summary>
    /// <returns></returns>
    [Route("api/[controller]/agences/Filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Agence>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgences([FromQuery] Guid? groupementId, [FromQuery] AgenceFiltre filtre)
    {
        FiltrerAgencesQuery query = new() { GroupementId = groupementId, Filtre = filtre };

        List<Agence> result = await _mediator.Send(query);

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
        RecupererAgenceParIdQuery command = new RecupererAgenceParIdQuery() { Id = agenceId };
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
    /// <param name="agenceId"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}")]
    [HttpPut]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgence([FromRoute] Guid agenceId, [Required][FromBody] ModifierAgenceCommand command)
    {
        if (command.Agence.Id != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        Agence result = await _mediator.Send(command);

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
    /// Ajouter une liste de groupements à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="groupementsIds"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/groupements")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterGroupementsAgence([Required][FromRoute] Guid agenceId, [Required][FromBody] List<Guid> groupementsIds)
    {
        AjouterGroupementsAgenceCommand command = new AjouterGroupementsAgenceCommand() { AgenceId = agenceId, GroupementsIds = groupementsIds };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Retirer une liste de groupements d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="groupementsIds"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/groupements")]
    [HttpDelete]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RetirerGroupementsAgence([Required][FromRoute] Guid agenceId, [Required][FromBody] List<Guid> groupementsIds)
    {
        RetirerGroupementsAgenceCommand command = new RetirerGroupementsAgenceCommand() { AgenceId = agenceId, GroupementsIds = groupementsIds };
        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les groupements d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/groupements")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Groupement>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerGroupementsAgence([Required][FromRoute] Guid agenceId, [FromQuery] GroupementFiltre filtre)
    {
        FiltrerGroupementsQuery query = new FiltrerGroupementsQuery() { AgenceId = agenceId, Filtre = filtre };
        List<Groupement> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les interlocuteurs d'une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/interlocuteurs")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Interlocuteur>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerAgenceInterlocuteurs([Required][FromRoute] Guid agenceId, [FromQuery] InterlocuteurFiltre filtre)
    {
        if (filtre.AgenceId != agenceId)
            throw new Exception("Vous devez renseigner un seul identifiant d'agence");

        FiltrerInterlocuteursQuery query = new() { Filtre = filtre };
        List<Interlocuteur> result = await _mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Ajouter une compagnie à une agence
    /// </summary>
    /// <param name="agenceId"></param>
    /// <param name="compagnieId"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{agenceId}/compagnies/{compagnieId}/ajouter")]
    [HttpPost]
    [ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AjouterCompagnie([Required][FromRoute] Guid agenceId, [Required][FromRoute] Guid compagnieId)
    {
        AjouterAgenceCompagnieCommand command = new AjouterAgenceCompagnieCommand() { AgenceId = agenceId, CompagnieId = compagnieId };
        AgenceCompagnie result = await _mediator.Send(command);

        return Ok(result);
    }
}
