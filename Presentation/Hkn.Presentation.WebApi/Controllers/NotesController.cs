using Asp.Versioning;
using AutoMapper;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs.Modules.Notes;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers;

[ApiVersion(1.0, "dev")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class NotesController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public NotesController(
        IMapper mapper,
        IMediator mediator)
    {
        _mapper = mapper;
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(NoteEndpointPolicies.GetAll)]
    [ProducesResponseType(typeof(List<DocumentDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync()
    {
        IEnumerable<Note> notes = await _mediator.Send(new ListerNotesQuery());

        return Ok(_mapper.Map<List<DocumentDTO>>(notes));
    }

    [HttpGet("{id:Guid}")]
    [Authorize(NoteEndpointPolicies.Get)]
    [ProducesResponseType(typeof(DocumentDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync([Required][FromRoute] Guid id)
    {
        Note note = await _mediator.Send(new ObtenirNoteQuery
        {
            NoteId = id,
        });

        return Ok(_mapper.Map<DocumentDTO>(note));
    }

    [HttpPost]
    [Authorize(NoteEndpointPolicies.Post)]
    [ProducesResponseType(typeof(DocumentDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostAsync([Required][FromBody] DocumentDTO noteDTO)
    {
        Note note = _mapper.Map<Note>(noteDTO);
        note = await _mediator.Send(new CreerNoteCommand
        {
            Note = note,
        });

        return Ok(_mapper.Map<DocumentDTO>(note));
    }

    [HttpPut]
    [Authorize(NoteEndpointPolicies.Put)]
    [ProducesResponseType(typeof(DocumentDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutAsync([Required][FromBody] DocumentDTO noteDTO)
    {
        Note note = _mapper.Map<Note>(noteDTO);
        note = await _mediator.Send(new ModifierNoteCommand
        {
            Note = note,
        });

        return Ok(_mapper.Map<DocumentDTO>(note));
    }

    [HttpDelete("{noteId:Guid}")]
    [Authorize(NoteEndpointPolicies.Delete)]
    [ProducesResponseType(typeof(DocumentDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync([Required][FromQuery] Guid noteId)
    {
        Note note = await _mediator.Send(new SupprimerNoteCommand
        {
            NoteId = noteId,
        });

        return Ok(_mapper.Map<DocumentDTO>(note));
    }
}
