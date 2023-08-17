using AutoMapper;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Features;
using Hkn.Presentation.DTOs;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public UsersController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(UserEndpointPolicies.GetAll)]
        [ProducesResponseType(typeof(List<UserDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync()
        {
            IEnumerable<User> users = await _mediator.Send(new ObtenirUsersQuery());

            return Ok(_mapper.Map<List<UserDTO>>(users));
        }

        [HttpPut("{userId:Guid}/taches/affectee/{tacheId:Guid}")]
        [Authorize(TacheEndpointPolicies.Put)]
        [ProducesResponseType(typeof(TacheDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutTacheUserAsync(
            [Required][FromRoute] Guid tacheId,
            [Required][FromRoute] Guid userId)
        {
            Tache tache = await _mediator.Send(new ModifieAffectationTacheCommand
            {
                TacheId = tacheId,
                UserId = userId
            });

            return Ok(_mapper.Map<TacheDTO>(tache));
        }
    }
}
