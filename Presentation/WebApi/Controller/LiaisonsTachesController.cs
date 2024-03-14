using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Application.LiaisonsTaches.Features;
using Hkn.Application.Application.LiaisonsTaches.Models;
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
}
