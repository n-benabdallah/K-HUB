using Asp.Versioning;
using AutoMapper;
using Hkn.Application.Common.Models.Adresses;
using Hkn.Application.Infrastructures.Gouv.Features;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.DTOs;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers
{
    [ApiVersion(1.0, "dev")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class AdressesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public AdressesController(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(AdresseEndpointPolicies.Get)]
        [ProducesResponseType(typeof(List<AdresseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([Required][FromQuery] string query)
        {
            IEnumerable<Adresse> adresses = await _mediator.Send(new ObtenirAdressesParPertinenceQuery
            { 
                Recherche = query
            });

            return Ok(_mapper.Map<List<AdresseDTO>>(adresses));
        }
    }
}
