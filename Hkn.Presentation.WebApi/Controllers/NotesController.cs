using AutoMapper;
using Hkn.Application.Mediators;
using Hkn.Module.Notes.Models;
using Hkn.Presentation.DTOs;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hkn.Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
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

        [Authorize(NoteEndpointPolicies.GetAll)]
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            IEnumerable<Note> notes = await _mediator.Send(new ObtenirNotesQuery
            {
                Principal = User
            });

            return Ok(_mapper.Map<List<NoteDTO>>(notes));
        }
    }
}
