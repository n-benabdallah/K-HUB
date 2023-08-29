using Ardalis.GuardClauses;
using Asp.Versioning;
using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Users.Features;
using Hkn.Presentation.DTOs.Modules.Taches;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers;

[ApiVersion(1.0, "dev")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class TachesController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public TachesController(
        IMapper mapper,
        IMediator mediator)
    {
        _mapper = mapper;
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(TacheEndpointPolicies.GetAll)]
    [ProducesResponseType(typeof(List<TacheDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync()
    {
        IEnumerable<Tache> taches = await _mediator.Send(new ListerTachesQuery());

        return Ok(_mapper.Map<List<TacheDTO>>(taches));
    }

    [HttpGet("{id:Guid}")]
    [Authorize(TacheEndpointPolicies.Get)]
    [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync([Required][FromRoute] Guid id)
    {
        Guard.Against.Null(id);
        Guard.Against.Default(id);

        Tache tache = await _mediator.Send(new ObtenirTacheQuery
        {
            TacheId = id,
        });

        return Ok(_mapper.Map<TacheDTO>(tache));
    }

    [HttpPost]
    [Authorize(TacheEndpointPolicies.Post)]
    [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostAsync([Required][FromBody] TacheDTO tacheDTO)
    {
        Tache tache = _mapper.Map<Tache>(tacheDTO);
        tache = await _mediator.Send(new CreerTacheCommand
        {
            Tache = tache,
        });

        return Ok(_mapper.Map<TacheDTO>(tache));
    }

    [HttpPut]
    [Authorize(TacheEndpointPolicies.Put)]
    [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutAsync([Required][FromBody] TacheDTO tacheDTO)
    {
        Tache tache = _mapper.Map<Tache>(tacheDTO);
        tache = await _mediator.Send(new ModifierTacheCommand
        {
            Tache = tache,
        });

        return Ok(_mapper.Map<TacheDTO>(tache));
    }

    [HttpDelete("{tacheId:Guid}")]
    [Authorize(NoteEndpointPolicies.Delete)]
    [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync([Required][FromQuery] Guid tacheId)
    {
        Tache tache = await _mediator.Send(new SupprimerTacheCommand
        {
            TacheId = tacheId,
        });

        return Ok(_mapper.Map<TacheDTO>(tache));
    }

    [HttpPut("{tacheId:Guid}/affectee/{affectation}")]
    [Authorize(TacheEndpointPolicies.Put)]
    [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutTacheUserAsync(
    [Required][FromRoute] Guid tacheId,
    [FromRoute] string affectation = null)
    {
        _ = Guid.TryParse(affectation, out Guid userId);
        Tache tache = await _mediator.Send(new ModifieAffectationTacheCommand
        {
            TacheId = tacheId,
            UserId = userId
        });

        return Ok(_mapper.Map<TacheDTO>(tache));
    }

    [HttpGet("membres")]
    [Authorize(TacheEndpointPolicies.GetAll)]
    [ProducesResponseType(typeof(List<MembreDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMembresAsync()
    {
        IEnumerable<Membre> membres = await _mediator.Send(new ListerMembresQuery());

        return Ok(_mapper.Map<List<MembreDTO>>(membres));
    }
}
