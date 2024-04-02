using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controller;

[ApiController]
public class TachesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TachesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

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
    /// Récupération d'une tâche via son id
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
        LienTache result = await _mediator.Send(new RecupererTacheIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiensTaches")]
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

    // TODO : passer le filtre en paramètre
    [Route("api/[controller]/FiltrerTaches")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Tache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerTaches([FromQuery] string? titre, [FromQuery] TacheStatut? statut, [FromQuery] TacheCriticite? criticite,
        [FromQuery] TacheType? type, [FromQuery] TacheCategorie? categorie, [FromQuery] Guid? personneAffecteeId, [FromQuery] bool? inclureSupprime,
        [FromQuery] DateTimeOffset? affectationDate, [FromQuery] DateTimeOffset? suppressionDate, [FromQuery] DateTimeOffset? publicationDate,
        [FromQuery] DateTimeOffset? intervalleDateDebut, [FromQuery] DateTimeOffset? intervalleDateFin, [FromQuery] DateTimeOffset? debutTraitementDate,
        [FromQuery] DateTimeOffset? finTraitementDate)
    {
        TacheFiltre filtre = new()
        {
            Titre = titre,
            Statut = statut,
            Criticite = criticite,
            Type = type,
            Categorie = categorie,
            PersonneAffecteeId = personneAffecteeId,
            InclureSupprime = inclureSupprime,
            AffectationDate = affectationDate,
            SuppressionDate = suppressionDate,
            PublicationDate = publicationDate,
            IntervalleDateDebut = intervalleDateDebut,
            IntervalleDateFin = intervalleDateFin,
            DebutTraitementDate = debutTraitementDate,
            FinTraitementDate = finTraitementDate
        };
        FiltrerTachesQuery command = new() { Filtre = filtre };
        List<Tache> result = await _mediator.Send(command);

        return Ok(result);
    }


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

    [Route("api/[controller]/{id}/AffecterTache")]
    [HttpPut]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AffecterTache([Required][FromRoute] Guid id, [Required][FromQuery] AffecterTacheCommand command)
    {
        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/{id}/TraiterTache")]
    [HttpPut]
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

    [Route("api/[controller]/{id}/SuspendreTache")]
    [HttpPut]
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

    [Route("api/[controller]/{id}/RestituerTache")]
    [HttpPut]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerTache([Required][FromRoute] Guid id)
    {
        RestituerTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);

    }
    [Route("api/[controller]/{id}/SupprimerTache")]
    [HttpDelete]
    [ProducesResponseType(typeof(Tache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerTache([Required][FromRoute] Guid id)
    {
        SupprimerTacheCommand command = new() { Id = id };

        Tache result = await _mediator.Send(command);

        return Ok(result);
    }

}
