using AutoMapper;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Temporaries.Projets.Features;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Presentation.DTOs;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public ProjetsController(
            IMapper mapper,
            IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(ProjetEndpointPolicies.GetAll)]
        [ProducesResponseType(typeof(List<ProjetDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync()
        {
            IEnumerable<Projet> projets = await _mediator.Send(new ObtenirProjetsQuery
            {
                Principal = User
            });

            return Ok(_mapper.Map<List<ProjetDTO>>(projets));
        }

        [HttpGet("{id:Guid}/notes")]
        [Authorize(ProjetEndpointPolicies.Get)]
        [ProducesResponseType(typeof(List<NoteDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProjetNotesAsync([Required][FromRoute] Guid id)
        {
            IEnumerable<Note> notes = await _mediator.Send(new ObtenirProjetNotesQuery
            {
                ProjetId = id,
                Principal = User
            });

            return Ok(_mapper.Map<List<NoteDTO>>(notes));
        }

        [HttpGet("{id:Guid}")]
        [Authorize(ProjetEndpointPolicies.Get)]
        [ProducesResponseType(typeof(ProjetDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([Required][FromRoute] Guid id)
        {
            Projet projet = await _mediator.Send(new ObtenirProjetQuery
            {
                ProjetId = id,
                Principal = User
            });

            return Ok(_mapper.Map<ProjetDTO>(projet));
        }
    }
}
