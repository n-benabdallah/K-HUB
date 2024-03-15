using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Features;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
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

    [Route("api/[controller]/RecupererLiaisonNoteId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LiaisonNote), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonNoteId([FromRoute] Guid id)
    {
        LiaisonNote result = await _mediator.Send(new RecupererLiaisonNoteIdQuery() { Id = id });

        return Ok(result);
    }
    /*
    [Route("api/[controller]/RecupererLiaisonNotesCoucheMetier/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LiaisonNotes>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererLiaisonNotesCoucheMetier([FromQuery] Guid? id, [FromQuery] CoucheMetier? coucheMetier)
    {
        RecupererLiaisonNotesCoucheMetierQuery command = new() { CoucheMetierId = id, CoucheMetier = coucheMetier };
        List<LiaisonNotes> result = await _mediator.Send(command);

        return Ok(result);
    }
    */
    [Route("api/[controller]/FiltrerLiaisonsNotes/")]
    [HttpGet]
    [ProducesResponseType(typeof(List<LiaisonNote>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerLiaisonsNotes([FromQuery] Guid? coucheMetierId, [FromQuery] LiaisonNoteCoucheMetier? coucheMetier, 
        [FromQuery] Guid? utilisateurId, [FromQuery] NoteFiltre? noteFiltre)
    {
        LiaisonNoteFiltre filtre = new() { UtilisateurId = utilisateurId, CoucheMetierId = coucheMetierId, CoucheMetier = coucheMetier, NoteFiltre = noteFiltre };
        FiltrerLiaisonsNotesQuery command = new() { Filtre = filtre };
        List<LiaisonNote> result = await _mediator.Send(command);

        return Ok(result);
    }
}
