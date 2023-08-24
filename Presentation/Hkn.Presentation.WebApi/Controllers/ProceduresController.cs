using Asp.Versioning;
using AutoMapper;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.DTOs.Modules.Taches;
using Hkn.Presentation.WebApi.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hkn.Presentation.WebApi.Controllers;

[ApiVersion(1.0, "dev")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ProceduresController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public ProceduresController(
        IMapper mapper,
        IMediator mediator)
    {
        _mapper = mapper;
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(ProcedureEndpointPolicies.GetAll)]
    [ProducesResponseType(typeof(List<ProcedureDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync()
    {
        IEnumerable<Procedure> Procedures = await _mediator.Send(new ListerProceduresQuery());

        return Ok(_mapper.Map<List<ProcedureDTO>>(Procedures));
    }

    [HttpGet("{id:Guid}")]
    [Authorize(ProcedureEndpointPolicies.Get)]
    [ProducesResponseType(typeof(ProcedureDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAsync([Required][FromRoute] Guid id)
    {
        Procedure Procedure = await _mediator.Send(new ObtenirProcedureQuery
        {
            ProcedureId = id,
        });

        return Ok(_mapper.Map<ProcedureDTO>(Procedure));
    }

    [HttpPost]
    [Authorize(ProcedureEndpointPolicies.Post)]
    [ProducesResponseType(typeof(ProcedureDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostAsync([Required][FromBody] ProcedureDTO ProcedureDTO)
    {
        Procedure Procedure = _mapper.Map<Procedure>(ProcedureDTO);
        Procedure = await _mediator.Send(new CreerProcedureCommand
        {
            Procedure = Procedure,
        });

        return Ok(_mapper.Map<ProcedureDTO>(Procedure));
    }

    [HttpPut]
    [Authorize(ProcedureEndpointPolicies.Put)]
    [ProducesResponseType(typeof(ProcedureDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutAsync([Required][FromBody] ProcedureDTO ProcedureDTO)
    {
        Procedure Procedure = _mapper.Map<Procedure>(ProcedureDTO);
        Procedure = await _mediator.Send(new ModifierProcedureCommand
        {
            Procedure = Procedure,
        });

        return Ok(_mapper.Map<ProcedureDTO>(Procedure));
    }

    [HttpDelete("{ProcedureId:Guid}")]
    [Authorize(NoteEndpointPolicies.Delete)]
    [ProducesResponseType(typeof(ProcedureDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Dictionary<string, string[]>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync([Required][FromQuery] Guid ProcedureId)
    {
        Procedure Procedure = await _mediator.Send(new SupprimerProcedureCommand
        {
            ProcedureId = ProcedureId,
        });

        return Ok(_mapper.Map<ProcedureDTO>(Procedure));
    }
}
