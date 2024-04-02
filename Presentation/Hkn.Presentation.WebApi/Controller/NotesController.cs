using Hkn.Application.Modules.Notes.Enums;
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

    [Route("api/[controller]/RecupererNoteId/{id}")]
    [HttpGet]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RecupererNoteId([FromRoute] Guid id)
    {
        LienNote lienNote = await _mediator.Send(new RecupererNoteIdQuery() { Id = id });
        Note? result = lienNote.Note;
        return Ok(result);
    }

    // TODO : passer le filtre en paramètre
    [Route("api/[controller]/FiltrerNotes")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Note>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FiltrerNotes([FromQuery] NoteStatut? statut, [FromQuery] NoteCriticite? criticite, 
        [FromQuery] NoteVisibilite? visibilite, [FromQuery] string? commentaire, [FromQuery] bool? inclureSupprime, 
        [FromQuery] DateTimeOffset? creationDate, [FromQuery] DateTimeOffset? suppressionDate, [FromQuery] DateTimeOffset? modificationDate, 
        [FromQuery] DateTimeOffset? publicationDate, [FromQuery] DateTimeOffset? intervalleDateDebut, [FromQuery] DateTimeOffset? intervalleDateFin)
    {
        NoteFiltre filtre = new() {
            Statut = statut,
            Criticite = criticite,
            Visibilite = visibilite,
            Commentaire = commentaire,
            InclureSupprime = inclureSupprime,
            CreationDate = creationDate,
            SuppressionDate = suppressionDate,
            ModificationDate = modificationDate,
            PublicationDate = publicationDate,
            IntervalleDateDebut = intervalleDateDebut,
            IntervalleDateFin = intervalleDateFin 
        };
        FiltrerNotesQuery command = new() { Filtre = filtre };
        List<Note> result = await _mediator.Send(command);
        return Ok(result);
    }

    [Route("api/[controller]/CreerNote")]
    [HttpPost]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreerNote([Required][FromBody] CreerNoteCommand command)
    {
        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/PublierNote/{id}")]
    [HttpPut]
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

    [Route("api/[controller]/ModifierNote")]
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

    [Route("api/[controller]/RestituerNote/{id}")]
    [HttpPut]
    [ProducesResponseType(typeof(Note), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestituerNoteId([Required][FromRoute] Guid id)
    {
        RestituerNoteCommand command = new() { Id = id };

        Note result = await _mediator.Send(command);

        return Ok(result);
    }

    [Route("api/[controller]/SupprimerNote/{id}")]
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
}
