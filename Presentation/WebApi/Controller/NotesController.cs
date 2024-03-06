using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controller;


[ApiController]
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }
    [Route("api/[controller]/CreerNote")]
    [HttpPost]
    //[Authorize(NoteEndpointPolicies.Post)]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerNote([Required][FromBody] CreerNoteCommand command)
    {
        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/PublierNote")]
    [HttpPut]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PublierNote([Required][FromBody] PublierNoteCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/ModifierNote")]
    [HttpPut]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierNote([Required][FromBody] ModifierNoteCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/RestituerNote")]
    [HttpPut]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerNote([Required][FromBody] RestituerNoteCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/SupprimerNote")]
    [HttpDelete]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerNote([Required][FromBody] SupprimerNoteCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/RecupererNotes")]
    [HttpPost]
    [ProducesResponseType(typeof(List<Note>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererNotes([FromBody] RecupererNotesCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/RecupererNote/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererNote([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new RecupererNoteCommand() { Id = id});

        return Ok(result);
    }
}


    

