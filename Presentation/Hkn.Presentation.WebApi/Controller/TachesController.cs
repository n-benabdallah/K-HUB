using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public class TachesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TachesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Créer une tâche
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerTache([Required][FromBody] CreerTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Récupérer une tâche via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienTache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLienTacheId([FromRoute] Guid id)
    {
        LienTache result = await _mediator.Send(new RecupererTacheByIdQuery() { Id = id });

        return Ok(result);
    }

    //[Route("api/[controller]/RecupererTacheId/{id}")]
    //[HttpGet]
    //[ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    //[ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> RecupererTacheId([FromRoute] Guid id)
    //{
    //    LienTache lienTache = await _mediator.Send(new RecupererTacheIdQuery() { Id = id });
    //    Tache? result = lienTache.Tache;

    //    return Ok(result);
    //}

    /// <summary>
    /// Filtrer les liens des tâches
    /// </summary>
    /// <param name="coucheMetierId"></param>
    /// <param name="coucheMetier"></param>
    /// <param name="createurId"></param>
    /// <param name="tacheFiltre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer-liens")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienTache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLienTaches([FromQuery] Guid? coucheMetierId, [FromQuery] LienTacheCoucheMetier? coucheMetier,
        [FromQuery] Guid? createurId, [FromQuery] TacheFiltre? tacheFiltre)
    {
        LienTacheFiltre filtre = new() { CreateurId = createurId, CoucheMetierId = coucheMetierId, CoucheMetier = coucheMetier, TacheFiltre = tacheFiltre };
        FiltrerLiensTachesQuery command = new() { Filtre = filtre };
        List<LienTache> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les tâches
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Tache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTaches([FromQuery] TacheFiltre filtre)
    {
        FiltrerTachesQuery command = new() { Filtre = filtre };
        List<Tache> result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Modifier une tâche
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierTache([Required][FromRoute] Guid id, [Required][FromBody] ModifierTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Affecter une personne à une tâche
    /// </summary>
    /// <param name="id"></param>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/affecter")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AffecterTache([Required][FromRoute] Guid id, [Required][FromQuery] AffecterTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Lancer le traitement d'une tâche
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/traiter")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> TraiterTache([Required][FromRoute] Guid id)
    {
        TraiterTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Suspendre une tâche
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/suspendre")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SuspendreTache([Required][FromRoute] Guid id)
    {
        SuspendreTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer une tâche qui a été supprimée
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerTache([Required][FromRoute] Guid id)
    {
        RestaurerTacheCascadeCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);

    }

    /// <summary>
    /// Supprimer une tâche
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTache([Required][FromRoute] Guid id)
    {
        SupprimerTacheCascadeCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);
    }
}
