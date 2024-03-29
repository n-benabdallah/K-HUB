using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
public class LiensNotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LiensNotesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("api/[controller]/RecupererLienNoteId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienNote), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLienNoteId([FromRoute] Guid id)
    {
        LienNote result = await _mediator.Send(new RecupererNoteIdQuery() { Id = id });

        return Ok(result);
    }

    [Route("api/[controller]/FiltrerLiensNotes/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LienNote>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiensNotes([FromQuery] Guid? coucheMetierId, [FromQuery] LienNoteCoucheMetier? coucheMetier, 
        [FromQuery] Guid? utilisateurId, [FromQuery] NoteFiltre? noteFiltre)
    {
        LienNoteFiltre filtre = new() { CreateurId = utilisateurId, CoucheMetierId = coucheMetierId, CoucheMetier = coucheMetier, NoteFiltre = noteFiltre };
        FiltrerLiensNotesQuery command = new() { Filtre = filtre };
        List<LienNote> result = await _mediator.Send(command);

        return Ok(result);
    }
}
