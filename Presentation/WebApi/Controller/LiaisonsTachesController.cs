using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Application.LiaisonsTaches.Enums;
using Hkn.Application.Application.LiaisonsTaches.Features;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
public class LiaisonsTachesController : ControllerBase
{
    private readonly IMediator _mediator;
    public LiaisonsTachesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLiaisonTacheId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LiaisonTache), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonTacheId([FromRoute] Guid id)
    {
        LiaisonTache result = await _mediator.Send(new RecupererLiaisonTacheIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiaisonsTaches/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LiaisonTache>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiaisonTaches([FromQuery] Guid? coucheMetierId, [FromQuery] LiaisonTacheCoucheMetier? coucheMetier, 
        [FromQuery] Guid? utilisateurId, [FromQuery] TacheFiltre? tacheFiltre)
    {
        LiaisonTacheFiltre filtre = new() { UtilisateurId = utilisateurId, CoucheMetierId = coucheMetierId, CoucheMetier = coucheMetier, TacheFiltre = tacheFiltre };
        FiltrerLiaisonsTachesQuery command = new() { Filtre = filtre };
        List<LiaisonTache> result = await _mediator.Send(command);

        return Ok(result);
    }
}
