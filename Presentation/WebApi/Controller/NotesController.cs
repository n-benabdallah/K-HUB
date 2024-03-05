using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controller;

[Route("api/[controller]")]
[ApiController]
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    //[Authorize(NoteEndpointPolicies.Post)]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostAsync([Required][FromBody] Note note)
    {
        Note result = await _mediator.Send(new CreerNoteCommand
        {
            Note = note,
        });

        return Ok(note);
    }
}
