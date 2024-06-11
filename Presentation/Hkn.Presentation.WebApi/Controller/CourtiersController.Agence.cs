using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

public partial class CourtiersController : ControllerBase
{
    /// <summary>
    /// Créer une agence
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/")]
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
    /// Supprimer (logiquement) une agence ainsi que ses données en cascade
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerAgence([Required][FromRoute] Guid id)
    {
        SupprimerAgenceCascadeCommand command = new() { Id = id };

        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une agence
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/modifier")]
    [HttpPut]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierAgence([Required][FromRoute] Guid id, [Required][FromBody] ModifierAgenceCommand command)
    {
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Récupérer une agence via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}")]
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
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerAgence([Required][FromRoute] Guid id)
    {
        RestaurerAgenceCascadeCommand command = new() { Id = id };

        Agence result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Suspendre une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/suspendre")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SuspendreAgence([Required][FromRoute] Guid id)
    {
        SuspendreAgenceCommand command = new() { AgenceId = id };
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Fermer une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/fermer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FermerAgence([Required][FromRoute] Guid id)
    {
        FermerAgenceCommand command = new() { AgenceId = id };
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Radier une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/radier")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RadierAgence([Required][FromRoute] Guid id)
    {
        RadierAgenceCommand command = new() { AgenceId = id };
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Activer une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/activer")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ActiverAgence([Required][FromRoute] Guid id)
    {
        ActiverAgenceCommand command = new() { AgenceId = id };
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Reactiver une agence
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/agences/{id}/reactiver")]
    [HttpPost]
    [ProducesResponseType(typeof(Agence), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReactiverAgence([Required][FromRoute] Guid id)
    {
        ReactiverAgenceCommand command = new() { AgenceId = id };
        Agence result = await _mediator.Send(command);

        return Ok(result);

    }

    //// TODO : déplacer dans agence
    ///// <summary>
    ///// Ajouter une compagnie à une agence
    ///// </summary>
    ///// <param name="command"></param>
    ///// <returns></returns>
    //[Route("api/[controller]/agences/compagnies/ajouter")]
    //[HttpPost]
    //[ProducesResponseType(typeof(AgenceCompagnie), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> AjouterCompagnie([Required][FromBody] AjouterAgenceCompagnieCommand command)
    //{
    //    AgenceCompagnie result = await _mediator.Send(command);

    //    return Ok(result);
    //}
}
