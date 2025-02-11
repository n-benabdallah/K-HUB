using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controller;

/// <summary>
/// 
/// </summary>
[ApiController]
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Créer une note
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]")]
    [HttpPost]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerNote([Required][FromBody] CreerNoteCommand command)
    {
        Note result = await _mediator.Send(command);

        return CreatedAtAction(nameof(RecupererNoteId), new { id = result.Id }, result);
    }

    /// <summary>
    /// Récupérer une note via son id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(LienNote), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererNoteId([FromRoute] Guid id)
    {
        LienNote result = await _mediator.Send(new RecupererNoteParIdQuery() { Id = id });
        //Note? result = lienNote.Note;
        return Ok(result);
    }

    /// <summary>
    /// Modifier une note
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ModifierNote([Required][FromBody] ModifierNoteCommand command)
    {
        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Supprimer une note
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}")]
    [HttpDelete]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SupprimerNote([Required][FromRoute] Guid id)
    {
        SupprimerNoteCommand command = new() { Id = id };

        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Filtrer les liens des notes
    /// </summary>
    /// <param name="coucheMetierId"></param>
    /// <param name="coucheMetier"></param>
    /// <param name="utilisateurId"></param>
    /// <param name="noteFiltre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer-liens")]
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

    /// <summary>
    /// Filtrer les notes
    /// </summary>
    /// <param name="filtre"></param>
    /// <returns></returns>
    [Route("api/[controller]/filtrer")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Note>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerNotes([FromQuery] NoteFiltre filtre)
    {
        FiltrerNotesQuery command = new() { Filtre = filtre };
        List<Note> result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Publier une note
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/publier")]
    [HttpPost]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PublierNote([Required][FromRoute] Guid id)
    {
        PublierNoteCommand command = new() { Id = id };

        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    /// <summary>
    /// Restaurer une note qui a été supprimée
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Route("api/[controller]/{id}/restaurer")]
    [HttpPost]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestaurerNoteId([Required][FromRoute] Guid id)
    {
        RestaurerNoteCommand command = new() { Id = id };

        Note result = await _mediator.Send(command);

        return Ok(result);
    }
}
