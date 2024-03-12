using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
public class LiaisonsNotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiaisonsNotesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLiaisonNotesId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LiaisonNotes), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonNotesId([FromRoute] Guid id)
    {
        LiaisonNotes result = await _mediator.Send(new RecupererLiaisonNotesIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/RecupererLiaisonNotesCoucheMetier/")]
    [HttpPost]
    [ProducesResponseType(typeof(List<LiaisonNotes>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonNotesCoucheMetier([FromBody] RecupererLiaisonNotesCoucheMetierQuery command)
    {
        List<LiaisonNotes> result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiaisonNotes/")]
    [HttpPost]
    [ProducesResponseType(typeof(List<LiaisonNotes>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiaisonNotes([FromBody] FiltrerLiaisonsNotesQuery command)
    {
        List<LiaisonNotes> result = await _mediator.Send(command);

        return Ok(result);
    }
}
